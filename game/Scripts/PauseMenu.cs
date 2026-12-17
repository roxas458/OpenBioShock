// Modified by OpenBioShock, 2026-12-14: interface and campaign reliability.
using Godot;

namespace DeepSea.Game;

/// <summary>Pauses the campaign while the player uses the desktop or menu.</summary>
public partial class PauseMenu : CanvasLayer
{
    private Input.MouseModeEnum _previousMouseMode;
    private Button _resume = null!;
    private VBoxContainer _actions = null!;
    private VBoxContainer _options = null!;
    private Button _optionsButton = null!;

    public event Action? QuitRequested;
    public event Action? SaveRequested;
    public event Action? LoadRequested;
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
        save.Pressed += () => { Resume(); SaveRequested?.Invoke(); };
        var load = ClassicMenuStyle.Action("Load","Load Game");
        actions.AddChild(load);
        load.Pressed += () => { Resume(); LoadRequested?.Invoke(); };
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
        _options.Hide(); _actions.Show();
        _previousMouseMode = Input.MouseMode;
        GetTree().Paused = true;
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Visible = true;
        _resume.GrabFocus();
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (Visible && input.IsActionPressed("ui_cancel") && !input.IsEcho())
        {
            GetViewport().SetInputAsHandled();
            if (_options.Visible) CloseOptions();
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
