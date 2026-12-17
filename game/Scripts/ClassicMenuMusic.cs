using DeepSea.Core;
using DeepSea.Packages;
using Godot;

namespace DeepSea.Game;

/// <summary>Optional music from the player's installed original FSB banks.
/// Unknown or ambiguous names remain silent, without bundling retail media.</summary>
public partial class ClassicMenuMusic : Node
{
    private AudioStreamPlayer _player=null!;
    private long _generation;
    private string? _root;
    public override void _Ready()
    {
        _player=new AudioStreamPlayer { Name="LocalMenuMusic" };
        AddChild(_player);
    }

    public async void Start(string root)
    {
        if (_root==root) return;
        Stop();
        _root=root;
        long generation=_generation;
        try
        {
            var audio=await Task.Run(() =>
            {
                var catalog=new FsbAudioCatalog(Path.Combine(root,"Content","Sounds_Windows"));
                var matches=catalog.Samples.Where(s=>ClassicMenuPolicy.IsMenuMusicName(
                    FsbAudioCatalog.NormalizeSampleKey(s.SampleName))).Take(2).ToArray();
                return matches.Length==1 ? FsbAudioCatalog.Decode(matches[0],60) : null;
            });
            if (generation!=_generation || !GodotObject.IsInstanceValid(this) || !IsInsideTree() || audio is null ||
                audio.Pcm16Bytes.Length==0 || audio.Channels is <1 or >2) return;
            var stream=new AudioStreamWav
            {
                Format=AudioStreamWav.FormatEnum.Format16Bits, MixRate=audio.SampleRate,
                Stereo=audio.Channels==2, Data=audio.Pcm16Bytes, LoopMode=AudioStreamWav.LoopModeEnum.Forward,
                LoopEnd=audio.Pcm16Bytes.Length/(audio.Channels*2)
            };
            _player.Stream=stream;
            UpdateVolume(ClassicUiPreferences.Volume);
            _player.Play();
        }
        catch(Exception ex) when(ex is not OutOfMemoryException)
        {
            if(generation==_generation && GodotObject.IsInstanceValid(this))
                GD.PushWarning("Local menu music unavailable: "+ex.GetType().Name);
        }
    }
    public void UpdateVolume(float value)
    {
        if (!GodotObject.IsInstanceValid(_player)) return;
        value=ClassicMenuPolicy.Volume(value);
        _player.VolumeDb=value<=0.0001f?-80f:Mathf.LinearToDb(value);
    }
    public void Stop()
    {
        _generation++;
        _root=null;
        if (!GodotObject.IsInstanceValid(_player)) return;
        _player.Stop();
        var previous=_player.Stream;
        _player.Stream=null;
        previous?.Dispose();
    }
    public override void _ExitTree()=>Stop();
}
