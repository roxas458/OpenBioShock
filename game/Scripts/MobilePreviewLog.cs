using DeepSea.Core;
using Godot;

namespace DeepSea.Game;

internal static class MobilePreviewLog
{
    private static readonly object Gate=new();
    internal static void Write(string stage,string? detail=null)
    {
        if(!MobileRenderingPolicy.MobilePlatform(OS.GetName()) &&
            System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_MOBILE_DIAGNOSTICS")!="1") return;
        try
        {
            lock(Gate)
            {
                string path=ProjectSettings.GlobalizePath("user://diagnostics/mobile-preview.log");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                if(File.Exists(path) && MobilePreviewPolicy.RotateLog(new FileInfo(path).Length))
                    File.Move(path,path+".previous",true);
                File.AppendAllText(path,$"{DateTime.UtcNow:O} {MobilePreviewPolicy.CleanLogValue(stage)} {MobilePreviewPolicy.CleanLogValue(detail)}\n");
            }
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or NotSupportedException)
        { GD.PushWarning("OpenBS mobile diagnostics unavailable."); }
    }
}
