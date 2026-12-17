using DeepSea.Core;
using Godot;

namespace DeepSea.Game;

/// <summary>Independent UI preference file shared by the main and pause menus.</summary>
internal static class ClassicUiPreferences
{
    private const string Path = "user://classic-ui.cfg";
    internal static float Volume { get; private set; } = 1f;
    internal static bool Subtitles { get; private set; } = true;
    internal static void Load()
    {
        using var cfg=new ConfigFile();
        if(cfg.Load(Path)!=Error.Ok){Volume=1f;Subtitles=true;return;}
        Volume=ClassicMenuPolicy.Volume((float)cfg.GetValue("audio","volume",1.0).AsDouble());
        Subtitles=cfg.GetValue("interface","subtitles",true).AsBool();
    }
    internal static void SetVolume(float value) { Volume=ClassicMenuPolicy.Volume(value); Save(); }
    internal static void SetSubtitles(bool enabled) { Subtitles=enabled; Save(); }
    private static void Save()
    {
        using var cfg=new ConfigFile();
        cfg.SetValue("audio","volume",Volume);
        cfg.SetValue("interface","subtitles",Subtitles);
        if(cfg.Save(Path)!=Error.Ok) GD.PushWarning("Could not save interface preferences.");
    }
    internal static void AddOptions(VBoxContainer parent, Action<float>? volumeChanged=null)
    {
        parent.AddChild(new Label { Text="Master volume" });
        var slider=new HSlider { MinValue=0,MaxValue=1,Step=0.05,Value=Volume,
            CustomMinimumSize=new Vector2(240,28),FocusMode=Control.FocusModeEnum.All };
        parent.AddChild(slider);
        slider.ValueChanged += value=>{SetVolume((float)value);volumeChanged?.Invoke(Volume);};
        var subtitles=new CheckButton { Text="Subtitles",ButtonPressed=Subtitles };
        parent.AddChild(subtitles);
        subtitles.Toggled += SetSubtitles;
    }
}
