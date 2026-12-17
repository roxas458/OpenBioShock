// Modified by OpenBioShock, 2026-12-14: interface and campaign reliability.
using Godot;
using DeepSea.Core;

namespace DeepSea.Game;

/// <summary>Pauses the campaign while the player uses the desktop or menu.</summary>
public partial class PauseMenu : CanvasLayer
{
    private Input.MouseModeEnum _previousMouseMode;
    private Button _resume = null!;
    private VBoxContainer _actions = null!;
    private VBoxContainer _options = null!;
    private Button _optionsButton = null!;
    private VBoxContainer _slots = null!;
    private Button? _slotOrigin;
    private ConfirmationDialog _overwrite = null!;
    private int _pendingSlot;
    private VBoxContainer _inventory = null!;
    private Button _inventoryButton = null!;
    public Func<PlayerState?>? InventorySource {get;set;}

    public event Action? QuitRequested;
    public event Action<int>? SaveRequested;
    public event Action<int>? LoadRequested;
    public event Action? MainMenuRequested;
    public event Action<float>? VolumeChanged;

    public override void _Ready()
    {
        Layer = 25;
        ProcessMode = ProcessModeEnum.WhenPaused;
        Visible = false;

        var backdrop = new ColorRect
        {
            Color = new Color("0d1925d9"),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center = new CenterContainer();
        backdrop.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var frame = new PanelContainer();
        frame.AddThemeStyleboxOverride("panel",ClassicMenuStyle.Frame());
        center.AddChild(frame);
        var stack = new VBoxContainer();
        frame.AddChild(stack);
        var actions = new VBoxContainer { CustomMinimumSize = new Vector2(330, 0) };
        _actions=actions;
        actions.AddThemeConstantOverride("separation", 8);
        stack.AddChild(actions);
        var title = new Label
        {
            Text = "PAUSED",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        title.AddThemeColorOverride("font_color", new Color("e2bd81"));
        title.AddThemeFontSizeOverride("font_size", 32);
        actions.AddChild(title);

        _resume = ClassicMenuStyle.Action("Resume","Resume Game");
        actions.AddChild(_resume);
        _resume.Pressed += Resume;
        var save = ClassicMenuStyle.Action("Save","Save Game");
        actions.AddChild(save);
        save.Pressed += () => ShowSlots(true,save);
        var load = ClassicMenuStyle.Action("Load","Load Game");
        actions.AddChild(load);
        load.Pressed += () => ShowSlots(false,load);
        _inventoryButton=ClassicMenuStyle.Action("Inventory","Inventory");
        actions.AddChild(_inventoryButton);
        _inventoryButton.Pressed+=ShowInventory;
        _optionsButton=ClassicMenuStyle.Action("Options","Options");
        actions.AddChild(_optionsButton);
        _optionsButton.Pressed+=ShowOptions;
        var main=ClassicMenuStyle.Action("MainMenu","Main Menu");
        actions.AddChild(main);
        var confirm=new ConfirmationDialog { Title="Return to Main Menu", DialogText="Unsaved progress will be lost. Return to the main menu?" };
        AddChild(confirm);
        main.Pressed+=()=>confirm.PopupCentered();
        confirm.Confirmed+=()=>MainMenuRequested?.Invoke();
        var quit = ClassicMenuStyle.Action("QuitToDesktop","Quit to Desktop");
        actions.AddChild(quit);
        quit.Pressed += () => QuitRequested?.Invoke();
        _options=new VBoxContainer { Visible=false,CustomMinimumSize=new Vector2(330,0) };
        stack.AddChild(_options);
        ClassicUiPreferences.AddOptions(_options,volume=>VolumeChanged?.Invoke(volume));
        var back=ClassicMenuStyle.Action("Back","Back");
        _options.AddChild(back);
        back.Pressed+=CloseOptions;
        _slots=new VBoxContainer { Visible=false,CustomMinimumSize=new Vector2(330,0) };
        stack.AddChild(_slots);
        _overwrite=new ConfirmationDialog { Title="Overwrite save",DialogText="Replace this save slot?" };
        AddChild(_overwrite);
        _overwrite.Confirmed+=()=>{Resume();SaveRequested?.Invoke(_pendingSlot);};
        _inventory=new VBoxContainer {Visible=false,CustomMinimumSize=new Vector2(420,0)};
        stack.AddChild(_inventory);
    }

    private void ShowSlots(bool writing,Button origin)
    {
        _slotOrigin=origin;
        _actions.Hide(); _slots.Show();
        foreach(Node child in _slots.GetChildren()){_slots.RemoveChild(child);child.QueueFree();}
        string root=ProjectSettings.GlobalizePath("user://saves");
        var entries=ClassicSaveSlots.List(root);
        for(int i=0;i<=ClassicSaveSlots.ManualCount;i++)
        {
            int slot=i;
            var entry=entries.FirstOrDefault(e=>e.Slot==slot);
            string label=(slot==0?"Quicksave":$"Slot {slot}")+" — "+(entry?.Map??"Empty");
            var button=ClassicMenuStyle.Action("Slot"+slot,label);
            button.Disabled=!writing && entry is null;
            _slots.AddChild(button);
            button.Pressed+=()=>
            {
                if(writing && (File.Exists(ClassicSaveSlots.FilePath(root,slot)) ||
                    File.Exists(ClassicSaveSlots.FilePath(root,slot)+".bak")))
                {
                    _pendingSlot=slot;
                    _overwrite.PopupCentered();
                    return;
                }
                Resume();
                if(writing) SaveRequested?.Invoke(slot); else LoadRequested?.Invoke(slot);
            };
        }
        var back=ClassicMenuStyle.Action("Back","Back");
        _slots.AddChild(back);
        back.Pressed+=CloseSlots;
        ClassicMenuStyle.LinkFocus(_slots);
        foreach(Node child in _slots.GetChildren())
            if(child is Button { Disabled:false } button){button.GrabFocus();break;}
    }

    private void CloseSlots()
    {
        _slots.Hide(); _actions.Show(); _slotOrigin?.GrabFocus();
    }

    private void ShowInventory()
    {
        if(InventorySource?.Invoke() is not PlayerState state)return;
        _actions.Hide(); _inventory.Show();
        foreach(Node child in _inventory.GetChildren()){_inventory.RemoveChild(child);child.QueueFree();}
        var title=new Label {Text="INVENTORY",Modulate=ClassicMenuStyle.Gold};
        title.AddThemeFontSizeOverride("font_size",28);
        _inventory.AddChild(title);
        var list=new ItemList {CustomMinimumSize=new Vector2(420,320),FocusMode=Control.FocusModeEnum.All};
        _inventory.AddChild(list);
        list.AddItem($"Health  {state.Health:F0} / {state.MaxHealth:F0}");
        list.AddItem($"EVE  {state.Eve:F0} / {state.MaxEve:F0}");
        list.AddItem($"Medkits  {state.MedKits}");
        list.AddItem($"EVE hypos  {state.EveHypos}");
        list.AddItem($"Money  {state.Dollars}");
        list.AddItem($"ADAM  {state.Adam}");
        list.AddItem($"Audio diaries  {state.AudioDiariesFound}");
        foreach(var item in state.ItemCounts.OrderBy(x=>x.Key,StringComparer.OrdinalIgnoreCase).Take(256))
            list.AddItem(DeepSea.Packages.LocalizationReader.MakeReadable(item.Key)+"  × "+item.Value);
        var back=ClassicMenuStyle.Action("Back","Back");
        _inventory.AddChild(back);
        back.Pressed+=CloseInventory;
        back.GrabFocus();
    }

    private void CloseInventory()
    {
        _inventory.Hide(); _actions.Show(); _inventoryButton.GrabFocus();
    }

    private void ShowOptions()
    {
        _actions.Hide(); _options.Show();
        foreach(Node child in _options.GetChildren())
            if(child is HSlider slider){slider.GrabFocus();break;}
    }

    private void CloseOptions()
    {
        _options.Hide(); _actions.Show(); _optionsButton.GrabFocus();
    }

    public void Open()
    {
        if (Visible) return;
        _options.Hide(); _slots.Hide(); _inventory.Hide(); _actions.Show();
        _previousMouseMode = Input.MouseMode;
        GetTree().Paused = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Visible = true;
        ClassicMenuStyle.LinkFocus(_actions);
        _resume.GrabFocus();
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (Visible && input.IsActionPressed("ui_cancel") && !input.IsEcho())
        {
            GetViewport().SetInputAsHandled();
            if (_options.Visible) CloseOptions();
            else if (_slots.Visible) CloseSlots();
            else if (_inventory.Visible) CloseInventory();
            else Resume();
        }
    }

    private void Resume()
    {
        Visible = false;
        GetTree().Paused = false;
        Input.MouseMode = _previousMouseMode;
    }
}
