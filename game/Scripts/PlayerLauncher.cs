// Modified by OpenBioShock: searchable mod asset inventory.
// Modified by OpenBioShock, 2026-12-15: opt-in Lua setting.
// Modified by OpenBioShock: data-only mod manager.
// Modified by OpenBioShock, 2026-12-14: alpha launcher validation.
// Modified by OpenBioShock, 2026-12-14: interface and campaign reliability.
// Modified by OpenBioShock, 2026-12-14: launcher branding.
using DeepSea.Core;
using DeepSea.Packages;
using System.Globalization;
using Godot;

namespace DeepSea.Game;

/// <summary>Collects the read-only installation roots before starting the interactive player.</summary>
public partial class PlayerLauncher : CenterContainer
{
    private const string SettingsPath = "user://launcher.cfg";
    private static readonly Color Brass = new("ceb785");
    private static readonly Color ReadyColor = new("9ad4b2");
    private static readonly Color AttentionColor = new("ffc39e");

    private readonly Label _originalFolder = new() { Name = "OriginalFolder" };
    private readonly Label _overlayFolder = new() { Name = "OverlayFolder" };
    private readonly Label _originalStatus = new() { Name = "OriginalStatus" };
    private readonly Label _overlayStatus = new() { Name = "OverlayStatus" };
    private readonly Label _saveError = new()
    {
        Text = "Could not save your selection. You may need to choose the folders again next time.",
        Visible = false, Modulate = AttentionColor, AutowrapMode = TextServer.AutowrapMode.WordSmart,
    };
    private readonly CheckButton _useOverlay = new() { Name = "UseOverlay", Text = "Use Remastered textures" };
    private readonly CheckButton _useScenery = new() { Name = "UseScenery", Text = "Add Remastered decorative scenery" };
    private readonly Button _play = new() { Name = "Play", Text = "Start campaign preview" };
    private readonly OptionButton _graphics = new() { Name = "GraphicsProfile" };
    private readonly OptionButton _fps = new() { Name = "FrameLimit" };
    private readonly SpinBox _sensitivity = new() { Name = "MouseSensitivity", MinValue = 0.1, MaxValue = 4, Step = 0.1 };
    private readonly SpinBox _fov = new() { Name = "CameraFov", MinValue = 50, MaxValue = 90, Step = 1 };
    private readonly CheckButton _fullscreen = new() { Text = "Fullscreen" };
    private static readonly string[] Profiles = ["performance", "balanced", "quality", "very-low", "mobile-preview"];
    private static readonly string[] Scales = ["auto", "100", "85", "70", "50", "adaptive"];
    private readonly OptionButton _scale = new() { Name = "RenderScale" };
    private static readonly int[] Limits = [0, 30, 60, 120, 144];
    private readonly FileDialog _picker = new()
    {
        Name = "FolderPicker", Access = FileDialog.AccessEnum.Filesystem,
        FileMode = FileDialog.FileModeEnum.OpenDir, ModeOverridesTitle = false, Exclusive = true,
        FolderCreationEnabled = false,
    };
    private string _original = "";
    private string _overlay = "";
    private bool _preferOverlay;
    private bool _preferScenery;
    private bool _pickingOverlay;
    private Action<string, string?, bool, ModPlan?, PlayerSaveState?> _start = null!;
    private PanelContainer _setupPanel = null!;
    private PanelContainer _mainPanel = null!;
    private VBoxContainer _menuActions = null!;
    private Label _menuStatus = null!;
    private bool _starting;
    private ClassicMenuMusic? _menuMusic;
    private ClassicMenuBackdrop? _backdrop;
    private string? _boundRoot;
    private static string SaveDirectory => ProjectSettings.GlobalizePath("user://saves");
    private ModCatalog? _catalog;
    private readonly CheckButton _allowScripts = new() { Text = "Run trusted Lua scripts this session (experimental)" };
    private readonly List<string> _modOrder = new();
    private readonly List<string> _modRows = new();
    private readonly ItemList _modList = new() { CustomMinimumSize = new Vector2(620, 220) };
    private readonly Label _modStatus = new() { AutowrapMode = TextServer.AutowrapMode.WordSmart };
    private static string ModsRoot => ProjectSettings.GlobalizePath("user://mods");
    private bool _smoke;

    public static void Open(Node game, Action<string, string?, bool, ModPlan?, PlayerSaveState?> start, bool smoke = false)
    {
        var previousMode = game.ProcessMode;
        game.ProcessMode = ProcessModeEnum.Disabled;
        var launcher = new PlayerLauncher { Name = "PlayerLauncher", ProcessMode = ProcessModeEnum.Always };
        launcher._smoke = smoke;
        launcher._start = (original, overlay, scenery, mods, save) =>
        {
            game.ProcessMode = previousMode;
            try
            {
                start(original, overlay, scenery, mods, save);
                launcher.QueueFree();
            }
            catch (Exception ex)
            {
                game.ProcessMode = ProcessModeEnum.Disabled;
                Input.MouseMode = Input.MouseModeEnum.Visible;
                GD.PushError($"Could not start the campaign: {ex}");
                var dialog = new AcceptDialog
                {
                    Name = "LoadError", Title = "Could not load campaign",
                    DialogText = "Check your BioShock (2007) files, then choose the installation again.",
                    OkButtonText = "Return to launcher", Exclusive = true,
                };
                launcher.AddChild(dialog);
                dialog.Confirmed += () => game.GetTree().ReloadCurrentScene();
                dialog.Canceled += () => game.GetTree().ReloadCurrentScene();
                dialog.PopupCentered();
            }
        };
        game.AddChild(launcher);
    }

    public override void _Ready()
    {
        if (!_smoke)
        {
            ClassicUiPreferences.Load();
            // The gameplay mixer may have left a scene fade on the shared bus.
            AudioServer.SetBusVolumeDb(0,0f);
            AudioServer.SetBusMute(0,false);
        }
        using var settings = new ConfigFile();
        if (!_smoke && Godot.FileAccess.FileExists(SettingsPath)) settings.Load(SettingsPath);
        _original = _smoke ? "" : ResolveFolder(settings, "original", () => MobileGameStorage.DefaultRoot(GamePaths.FindOriginalRoot()));
        _overlay = _smoke ? "" : ResolveFolder(settings, "overlay", () => GamePaths.FindRemasteredRoot());
        _preferOverlay = settings.GetValue("textures", "use_overlay", false).AsBool();
        _preferScenery = settings.GetValue("scenery", "use_overlay", false).AsBool();

        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(740, 0) };
        panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color("12282d"), BorderColor = Brass, BorderWidthTop = 2,
            ContentMarginLeft = 32, ContentMarginRight = 32, ContentMarginTop = 24, ContentMarginBottom = 24,
        });
        AddChild(panel);
        _setupPanel = panel;
        var column = new VBoxContainer { CustomMaximumSize = new Vector2(676, -1), PropagateMaximumSize = true };
        column.AddThemeConstantOverride("separation", 7);
        if (!_smoke)
        {
            var scroll=new ScrollContainer { CustomMinimumSize=new Vector2(620,520), SizeFlagsHorizontal=SizeFlags.ExpandFill, SizeFlagsVertical=SizeFlags.ExpandFill };
            panel.AddChild(scroll);
            scroll.AddChild(column);
        }
        else panel.AddChild(column);
        AddHeading(column, "Setup & Options", 32);
        column.AddChild(new Label { Text = "OpenBioShock 1.8.0 Alpha", Modulate = Brass });
        var browseOriginal = AddFolder(column, "BioShock (2007) PC installation", false, _originalFolder, _originalStatus);
        if (MobileRenderingPolicy.MobilePlatform(OS.GetName()) && !_smoke)
            AddMobileImport(column);
        column.AddChild(new HSeparator());
        AddFolder(column, "BioShock Remastered  ·  Optional visuals", true, _overlayFolder, _overlayStatus);
        column.AddChild(_useOverlay);
        _useOverlay.Toggled += enabled =>
        {
            _preferOverlay = enabled;
            Refresh();
            SaveSelection();
        };
        column.AddChild(_useScenery);
        _useScenery.Toggled += enabled =>
        {
            _preferScenery = enabled;
            SaveSelection();
        };
        column.AddChild(new HSeparator());
        AddHeading(column, "Graphics & controls", 20);
        AddSettings(column, settings);
        if (!_smoke) ClassicUiPreferences.AddOptions(column,value=>_menuMusic?.UpdateVolume(value));
        AddModManager(column, settings);
        var help = new Label
        {
            Text = "Press F10 in game to report a problem. Skeletal animations decode directly from " +
                "your BioShock (2007) installation without an external cache. Full campaign compatibility is not yet verified.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        column.AddChild(help);
        column.AddChild(_saveError);
        var actions = new HBoxContainer();
        column.AddChild(actions);
        _play.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        actions.AddChild(_play);
        _play.Text = "Return to main menu";
        _play.Pressed += ShowMainMenu;
        var quit = new Button { Text = "Exit" };
        actions.AddChild(quit);
        quit.Pressed += () => GetTree().Quit();

        _picker.SetCustomizationFlagEnabled(FileDialog.Customization.Delete, false);
        AddChild(_picker);
        _picker.DirSelected += folder =>
        {
            if (_pickingOverlay) _overlay = folder;
            else _original = folder;
            Refresh();
            SaveSelection();
        };
        Refresh();
        BuildMainMenu();
        if (!_smoke && !_play.Disabled) ShowMainMenu();
        else browseOriginal.GrabFocus();
        if (_smoke)
        {
            bool ready = IsInsideTree() && _play.IsInsideTree() && _play.Disabled &&
                _graphics.ItemCount == 5 && _scale.ItemCount == 6 && _fps.ItemCount == 5 && _useOverlay.Disabled &&
                !_useOverlay.ButtonPressed && !_useScenery.ButtonPressed && _originalStatus.Text.Length > 0 &&
                _mainPanel.IsInsideTree() && !_mainPanel.Visible && _menuActions.GetChildCount() >= 6;
            if (ready) GD.Print("OPENBS_LAUNCHER_SMOKE_OK");
            else GD.PushError("OPENBS_LAUNCHER_SMOKE_FAILED");
            GetTree().Quit(ready ? 0 : 1);
        }
    }

    private void AddModManager(VBoxContainer column, ConfigFile settings)
    {
        if (!_smoke)
        {
            _modOrder.AddRange(settings.GetValue("mods", "order", "").AsString().Split(',', StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase));
            ReloadMods();
        }
        var dialog = new AcceptDialog { Title = "OpenBS Mod Manager", Exclusive = true, OkButtonText = "Done" };
        AddChild(dialog);
        var body = new VBoxContainer { CustomMinimumSize = new Vector2(660, 360) };
        dialog.AddChild(body);
        body.AddChild(new Label { Text = "Enabled mods load top to bottom. Later mods win conflicts." });
        body.AddChild(_modList);
        var controls = new HBoxContainer();
        body.AddChild(controls);
        void ActionButton(string text, Action action)
        {
            var button = new Button { Text = text };
            controls.AddChild(button);
            button.Pressed += action;
        }
        string? Selected()
        {
            var indices = _modList.GetSelectedItems();
            return indices.Length > 0 && indices[0] < _modRows.Count ? _modRows[indices[0]] : null;
        }
        void Move(int direction)
        {
            string? id = Selected();
            if (id is null) return;
            int index = _modOrder.IndexOf(id), next = index + direction;
            if (index < 0 || next < 0 || next >= _modOrder.Count) return;
            (_modOrder[index], _modOrder[next]) = (_modOrder[next], _modOrder[index]);
            RefreshMods(id);
        }
        ActionButton("Enable / disable", () =>
        {
            if (Selected() is not string id) return;
            if (!_modOrder.Remove(id)) _modOrder.Add(id);
            RefreshMods(id);
        });
        ActionButton("Up", () => Move(-1));
        ActionButton("Down", () => Move(1));
        ActionButton("Rescan", () => { ReloadMods(); RefreshMods(); });
        ActionButton("Open folder", () =>
        {
            try { Directory.CreateDirectory(ModsRoot); OS.ShellOpen(ModsRoot); }
            catch (Exception ex) { _modStatus.Text = ex.Message; }
        });
        var inventory = new ItemList { CustomMinimumSize = new Vector2(620, 160) };
        var filter = new LineEdit { PlaceholderText = "Filter selected mod resources" };
        void ShowResources()
        {
            inventory.Clear();
            if (Selected() is not string id || _catalog?.Mods.FirstOrDefault(m => m.Id == id) is not OpenBsMod mod) return;
            var rows = mod.Textures.Keys.Select(k => "Texture: " + k)
                .Concat(mod.Sounds.Keys.Select(k => "Sound: " + k))
                .Concat(mod.Props.Select(p => "Model: " + p.Map + " / " + Path.GetFileName(p.Path)))
                .Concat(mod.ScriptPath is null ? Array.Empty<string>() : new[] {"Lua: map_loaded"})
                .Concat(mod.SaveLoadedScript is null ? Array.Empty<string>() : new[] {"Lua: save_loaded"})
                .Concat(mod.Requires.Select(k => "Requires: " + k));
            foreach (string row in rows.Where(row => row.Contains(filter.Text, StringComparison.OrdinalIgnoreCase))) inventory.AddItem(row);
        }
        filter.TextChanged += _ => ShowResources();
        _modList.ItemSelected += _ => ShowResources();
        body.AddChild(filter);
        body.AddChild(inventory);
        body.AddChild(_allowScripts);
        if (MobileRenderingPolicy.MobilePlatform(OS.GetName()))
        {
            _allowScripts.ButtonPressed=false;
            _allowScripts.Disabled=true;
            _allowScripts.TooltipText="Lua mod execution is disabled pending mobile AOT validation.";
        }
        body.AddChild(_modStatus);
        dialog.Confirmed += SaveSelection;
        var open = new Button { Name = "ModManager", Text = "Manage mods" };
        column.AddChild(open);
        open.Pressed += () => { ReloadMods(); RefreshMods(); dialog.PopupCentered(); };
    }

    private void ReloadMods()
    {
        try
        {
            _catalog = ModCatalog.Discover(ModsRoot);
            _modOrder.RemoveAll(id => !_catalog.Mods.Any(m => m.Id == id));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _catalog = null;
            _modStatus.Text = "Cannot read mods folder: " + ex.Message;
        }
    }

    private void RefreshMods(string? selected = null)
    {
        _modList.Clear();
        _modRows.Clear();
        if (_catalog is null) return;
        foreach (var mod in _catalog.Mods.OrderBy(m => _modOrder.Contains(m.Id) ? _modOrder.IndexOf(m.Id) : int.MaxValue))
        {
            _modRows.Add(mod.Id);
            _modList.AddItem((_modOrder.Contains(mod.Id) ? "[ON] " : "[OFF] ") + mod.Name + " " + mod.Version + " (" + mod.Id + ")");
        }
        if (selected is not null && _modRows.IndexOf(selected) is int index && index >= 0) _modList.Select(index);
        var plan = _catalog.Resolve(_modOrder);
        var messages = _catalog.Diagnostics.Concat(plan.Conflicts).Take(8).ToArray();
        _modStatus.Text = messages.Length == 0 ? $"{plan.ActiveMods.Count} active / {_modOrder.Count} enabled; no detected conflicts." : string.Join("\n", messages);
        SaveSelection();
    }

    private void AddSettings(VBoxContainer column, ConfigFile settings)
    {
        foreach (string profile in new[] { "Performance", "Balanced", "Quality", "Very Low", "Mobile Preview" }) _graphics.AddItem(profile);
        foreach (string scale in new[] { "Automatic", "100%", "85%", "70%", "50%", "Adaptive" }) _scale.AddItem(scale);
        _scale.Select(RuntimeTuning.ScaleIndex(settings.GetValue("graphics", "scale", IosPreviewPolicy.DefaultScale(OS.GetName())).AsString()));
        foreach (int limit in Limits) _fps.AddItem(limit == 0 ? "Unlimited" : $"{limit} FPS");
        string profileDefault = System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_RENDER_PROFILE") ?? "balanced";
        _graphics.Select(RuntimeTuning.ProfileIndex(settings.GetValue("graphics", "profile", profileDefault).AsString()));
        int fps = RuntimeTuning.FrameLimit(settings.GetValue("graphics", "fps", "0").AsString());
        _fps.Select(Array.IndexOf(Limits, fps));
        _sensitivity.Value = RuntimeTuning.MouseScale(settings.GetValue("controls", "mouse", System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_MOUSE_SCALE") ?? "1").AsString());
        _fov.Value = RuntimeTuning.CameraFov(settings.GetValue("controls", "fov", "62").AsString());
        _fullscreen.ButtonPressed = settings.GetValue("graphics", "fullscreen", false).AsBool();
        var grid = new GridContainer { Columns = 4 };
        grid.AddThemeConstantOverride("h_separation", 12);
        column.AddChild(grid);
        void Add(string name, Control control)
        {
            grid.AddChild(new Label { Text = name });
            control.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            grid.AddChild(control);
        }
        Add("Quality", _graphics);
        Add("3D resolution", _scale);
        Add("Frame limit", _fps);
        Add("Mouse scale", _sensitivity);
        Add("Vertical FOV", _fov);
        column.AddChild(_fullscreen);
        _graphics.ItemSelected += _ => SaveSelection();
        _scale.ItemSelected += _ => SaveSelection();
        _fps.ItemSelected += _ => SaveSelection();
        _sensitivity.ValueChanged += _ => SaveSelection();
        _fov.ValueChanged += _ => SaveSelection();
        _fullscreen.Toggled += _ => SaveSelection();
    }

    private void ApplySettings()
    {
        System.Environment.SetEnvironmentVariable("OPENBIOSHOCK_RENDER_PROFILE", Profiles[Math.Clamp(_graphics.Selected, 0, Profiles.Length - 1)]);
        System.Environment.SetEnvironmentVariable("OPENBIOSHOCK_MOUSE_SCALE", _sensitivity.Value.ToString(CultureInfo.InvariantCulture));
        System.Environment.SetEnvironmentVariable("OPENBIOSHOCK_CAMERA_FOV", _fov.Value.ToString(CultureInfo.InvariantCulture));
        System.Environment.SetEnvironmentVariable("OPENBIOSHOCK_RENDER_SCALE", Scales[Math.Clamp(_scale.Selected, 0, Scales.Length - 1)]);
        Engine.MaxFps = Limits[Math.Clamp(_fps.Selected, 0, Limits.Length - 1)];
        if (!MobileRenderingPolicy.MobilePlatform(OS.GetName()))
            DisplayServer.WindowSetMode(_fullscreen.ButtonPressed ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
    }

    private void AddMobileImport(VBoxContainer column)
    {
        var status=new Label { Text="Import a ZIP of your own original game Content folder, or copy it into the app's game-data/original folder.", AutowrapMode=TextServer.AutowrapMode.WordSmart };
        column.AddChild(status);
        var button=new Button { Text="Import original game ZIP" };
        column.AddChild(button);
        var cancel=new Button { Text="Cancel import", Disabled=true };
        column.AddChild(cancel);
        CancellationTokenSource? importCancellation=null;
        cancel.Pressed+=()=>importCancellation?.Cancel();
        bool android=string.Equals(OS.GetName(),"Android",StringComparison.OrdinalIgnoreCase);
        var picker=new FileDialog
        {
            Title="Select original game ZIP", FileMode=FileDialog.FileModeEnum.OpenFile,
            Access=android ? FileDialog.AccessEnum.Filesystem : FileDialog.AccessEnum.Userdata,
            UseNativeDialog=android, FolderCreationEnabled=false
        };
        picker.AddFilter("*.zip","ZIP archive","application/zip");
        AddChild(picker);
        button.Pressed+=()=>picker.PopupCenteredClamped(new Vector2I(860,560));
        picker.FileSelected+=async path=>
        {
            if (_mobileImportBusy) return;
            button.Disabled=true; cancel.Disabled=false; _play.Disabled=true; _mobileImportBusy=true;
            using var cts=new CancellationTokenSource();
            importCancellation=cts;
            try
            {
                MobilePreviewLog.Write("import_started");
                _original=await MobileGameStorage.ImportArchive(this,path,message=>status.Text=message,cts.Token);
                MobilePreviewLog.Write("import_validated");
                status.Text="Original data imported and validated.";
                SaveSelection();
            }
            catch(OperationCanceledException) { MobilePreviewLog.Write("import_canceled"); status.Text="Import canceled. Previous data retained."; }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or NotSupportedException)
            { MobilePreviewLog.Write("import_failed",ex.GetType().Name); status.Text="Import failed: "+ex.Message; }
            finally { importCancellation=null; _mobileImportBusy=false; button.Disabled=false; cancel.Disabled=true; Refresh(); }
        };
    }

    private bool _mobileImportBusy;

    private static string ResolveFolder(ConfigFile settings, string key, Func<string?> detect)
    {
        string saved = settings.GetValue("folders", key, "").AsString();
        if (!string.IsNullOrWhiteSpace(saved)) return saved;
        try { return detect() is string root ? Path.GetFullPath(root) : ""; }
        catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException
            or NotSupportedException) { return ""; }
    }

    private static void AddHeading(VBoxContainer parent, string text, int size)
    {
        var label = new Label { Text = text };
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", Brass);
        parent.AddChild(label);
    }

    private Button AddFolder(VBoxContainer column, string title, bool overlay, Label path, Label status)
    {
        AddHeading(column, title, 20);
        var row = new HBoxContainer();
        column.AddChild(row);
        path.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        path.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        row.AddChild(path);
        var browse = new Button { Name = overlay ? "BrowseOverlay" : "BrowseOriginal", Text = "Choose folder…" };
        row.AddChild(browse);
        browse.Pressed += () =>
        {
            _pickingOverlay = overlay;
            _picker.Title = overlay ? "Choose BioShock Remastered" : "Choose the original BioShock (2007) folder";
            string current = overlay ? _overlay : _original;
            if (Directory.Exists(current)) _picker.CurrentDir = current;
            _picker.PopupCenteredClamped(new Vector2I(860, 560));
        };
        status.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        column.AddChild(status);
        return browse;
    }

    private void Refresh()
    {
        _originalFolder.Text = _original.Length > 0 ? _original : "No folder selected";
        _originalFolder.TooltipText = _original;
        string? problem = InstallPreflight.CheckOriginal(_original);
        _originalStatus.Text = problem ?? "Ready to play the original campaign.";
        _originalStatus.Modulate = problem is null ? ReadyColor : AttentionColor;
        _play.Disabled = _mobileImportBusy || problem is not null;

        _overlayFolder.Text = _overlay.Length > 0 ? _overlay : "No folder selected";
        _overlayFolder.TooltipText = _overlay;
        string? overlayProblem = InstallPreflight.CheckRemastered(_overlay);
        _useOverlay.Disabled = overlayProblem is not null;
        _useOverlay.SetPressedNoSignal(_preferOverlay && !_useOverlay.Disabled);
        _useScenery.Disabled = !_useOverlay.ButtonPressed || !InstallPreflight.HasRemasteredMaps(_overlay);
        _useScenery.SetPressedNoSignal(_preferScenery && !_useScenery.Disabled);
        _overlayStatus.Text = _useOverlay.ButtonPressed
            ? "Remastered textures are on where available. Gameplay and audio use the 2007 files."
            : "Original 2007 textures will be used.";
        if (_overlay.Length > 0 && overlayProblem is not null) _overlayStatus.Text += " " + overlayProblem;
        if (_useOverlay.ButtonPressed && _useScenery.Disabled) _overlayStatus.Text += " No Remastered maps available for scenery.";
    }

    private void SaveSelection()
    {
        using var settings = new ConfigFile();
        settings.SetValue("mods", "order", string.Join(",", _modOrder));
        settings.SetValue("folders", "original", _original);
        settings.SetValue("folders", "overlay", _overlay);
        settings.SetValue("textures", "use_overlay", _preferOverlay);
        settings.SetValue("scenery", "use_overlay", _preferScenery);
        settings.SetValue("graphics", "profile", Profiles[Math.Clamp(_graphics.Selected, 0, Profiles.Length - 1)]);
        settings.SetValue("graphics", "scale", Scales[Math.Clamp(_scale.Selected, 0, Scales.Length - 1)]);
        settings.SetValue("graphics", "fps", Limits[Math.Clamp(_fps.Selected, 0, Limits.Length - 1)].ToString(CultureInfo.InvariantCulture));
        settings.SetValue("graphics", "fullscreen", _fullscreen.ButtonPressed);
        settings.SetValue("controls", "mouse", _sensitivity.Value.ToString(CultureInfo.InvariantCulture));
        settings.SetValue("controls", "fov", _fov.Value.ToString(CultureInfo.InvariantCulture));
        _saveError.Visible = settings.Save(SettingsPath) != Error.Ok;
    }

    private ModPlan? SelectedMods() => _catalog is null ? null :
        _catalog.Resolve(_modOrder) with { AllowScripts = _allowScripts.ButtonPressed };

    private bool CanRestore(PlayerSaveState? save)
    {
        if (save is null || _play.Disabled) return false;
        var plan = SelectedMods();
        return ClassicMenuPolicy.CanRestore(save, BsmLevelLoader.DiscoverCampaignMaps(_original),
            plan?.Signature ?? ModAssetRules.Signature([], false), (plan?.ActiveMods.Count ?? 0) > 0);
    }

    private Button AddMenuAction(string name, string title, Action run, bool disabled = false)
    {
        var button = ClassicMenuStyle.Action(name,title);
        button.Disabled = disabled;
        _menuActions.AddChild(button);
        button.Pressed += run;
        return button;
    }

    private void ClearActions()
    {
        foreach (Node child in _menuActions.GetChildren())
        {
            _menuActions.RemoveChild(child);
            child.QueueFree();
        }
    }

    private void FocusFirst()
    {
        ClassicMenuStyle.LinkFocus(_menuActions);
        foreach (Node child in _menuActions.GetChildren())
            if (child is Button { Disabled: false } button) { button.GrabFocus(); break; }
    }

    private void BuildMainMenu()
    {
        _mainPanel = new PanelContainer { Name = "ClassicMainMenu", Visible = false };
        _mainPanel.AddThemeStyleboxOverride("panel",ClassicMenuStyle.Frame());
        AddChild(_mainPanel);
        var layout = new HBoxContainer();
        layout.AddThemeConstantOverride("separation",28);
        _mainPanel.AddChild(layout);
        var column = new VBoxContainer { CustomMinimumSize = new Vector2(340,0) };
        column.AddThemeConstantOverride("separation",8);
        layout.AddChild(column);
        AddHeading(column,"OpenBioShock",44);
        column.AddChild(new Label { Text="ORIGINAL CAMPAIGN  /  2007", Modulate=Brass });
        column.AddChild(new HSeparator());
        _menuActions=new VBoxContainer { Name="MenuActions" };
        _menuActions.AddThemeConstantOverride("separation",6);
        column.AddChild(_menuActions);
        _menuStatus=new Label { AutowrapMode=TextServer.AutowrapMode.WordSmart,
            CustomMaximumSize=new Vector2(340,-1), Modulate=Brass };
        column.AddChild(_menuStatus);
        if (!MobileRenderingPolicy.MobilePlatform(OS.GetName()))
        {
            _backdrop=new ClassicMenuBackdrop { Name="UnderwaterBackdrop" };
            layout.AddChild(_backdrop);
        }
        if (!_smoke && !MobileRenderingPolicy.MobilePlatform(OS.GetName()))
        {
            _menuMusic=new ClassicMenuMusic();
            AddChild(_menuMusic);
        }
        // Keep the smoke test independent of retail files.
        PopulateMain();
    }

    private void PopulateMain()
    {
        ClearActions();
        ClassicSaveEntry? latest=null;
        if (!_smoke && !_play.Disabled)
            latest=ClassicSaveSlots.List(SaveDirectory).FirstOrDefault(e=>CanRestore(ClassicSaveSlots.Read(SaveDirectory,e.Slot,e.Backup)));
        bool canContinue=latest is not null;
        AddMenuAction("Continue","Continue",()=>
        {
            if(latest is not null) StartSelectedSave(latest.Slot,latest.Backup);
        },!canContinue);
        AddMenuAction("NewGame","New Game",ShowDifficulty,_play.Disabled);
        AddMenuAction("LoadGame","Load Game",ShowSaves,_play.Disabled);
        AddMenuAction("Options","Options",ShowSetup);
        AddMenuAction("Credits","Credits",ShowCredits);
        AddMenuAction("Exit","Exit",()=>GetTree().Quit());
        _menuStatus.Text=canContinue ? "Continue your saved campaign." : "Start a new campaign or configure your installation.";
    }

    private void ShowMainMenu()
    {
        Refresh();
        if (_play.Disabled) return;
        SaveSelection();
        _setupPanel.Hide();
        _mainPanel.Show();
        if(_boundRoot!=_original)
        {
            ClassicLocalAssets.Load(_original);
            _boundRoot=_original;
        }
        _backdrop?.RefreshMedia();
        _menuMusic?.Start(_original);
        PopulateMain();
        FocusFirst();
    }

    private void ShowSetup()
    {
        _menuMusic?.Stop();
        _backdrop?.StopMedia();
        _mainPanel.Hide();
        _setupPanel.Show();
        _graphics.GrabFocus();
    }

    private void ShowDifficulty()
    {
        ClearActions();
        _menuStatus.Text="Difficulty: Medium is the current engine baseline. Easy and Hard await original configuration parity.";
        AddMenuAction("Easy","Easy (not implemented)",()=>{},true);
        AddMenuAction("Medium","Medium",()=>StartCampaign(null));
        AddMenuAction("Hard","Hard (not implemented)",()=>{},true);
        AddMenuAction("Back","Back",ShowMainMenu);
        FocusFirst();
    }

    private void ShowSaves()
    {
        ClearActions();
        for(int i=0;i<=ClassicSaveSlots.ManualCount;i++)
        {
            int slot=i;
            var current=ClassicSaveSlots.Read(SaveDirectory,slot);
            var backup=ClassicSaveSlots.Read(SaveDirectory,slot,true);
            bool useBackup=current is null && backup is not null;
            var selected=current ?? backup;
            string title=slot==0?"Quicksave":$"Slot {slot}";
            AddMenuAction("Slot"+slot,title+" — "+(selected?.MapName??"Empty")+(useBackup?" (backup)":""),
                ()=>StartSelectedSave(slot,useBackup),!CanRestore(selected));
        }
        var quickBackup=ClassicSaveSlots.Read(SaveDirectory,0,true);
        AddMenuAction("Backup","Quicksave backup",()=>StartSelectedSave(0,true),!CanRestore(quickBackup));
        _menuStatus.Text="OpenBS save slots. A valid backup is offered when a slot is unreadable. Retail saves are not supported.";
        AddMenuAction("Back","Back",ShowMainMenu);
        FocusFirst();
    }

    private void ShowCredits()
    {
        ClearActions();
        _menuStatus.Text="OpenBioShock — independent GPL-3.0-only project. Based on Deep Sea Runtime by FrostySL and contributors. Original BioShock: Irrational Games / 2K. Not affiliated with the original publisher.";
        AddMenuAction("Back","Back",ShowMainMenu);
        FocusFirst();
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (!_smoke && _mainPanel.Visible && input.IsActionPressed("ui_cancel"))
        {
            GetViewport().SetInputAsHandled();
            PopulateMain();
            FocusFirst();
        }
    }

    private void StartSelectedSave(int slot,bool backup)
    {
        var save=ClassicSaveSlots.Read(SaveDirectory,slot,backup);
        if (!CanRestore(save)) { _menuStatus.Text="The selected save is no longer available or compatible."; return; }
        StartCampaign(save);
    }

    private void StartCampaign(PlayerSaveState? save)
    {
        if (_starting || IsQueuedForDeletion()) return;
        Refresh();
        if (_play.Disabled || (save is not null && !CanRestore(save))) return;
        _starting=true;
        SaveSelection();
        ApplySettings();
        _menuMusic?.Stop();
        _backdrop?.StopMedia();
        Hide();
        MobilePreviewLog.Write("launcher_play");
        _start(_original, _useOverlay.ButtonPressed ? _overlay : null, _useScenery.ButtonPressed, SelectedMods(), save);
    }
}
