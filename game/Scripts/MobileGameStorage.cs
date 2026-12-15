using DeepSea.Core;
using Godot;

namespace DeepSea.Game;

/// <summary>File-backed roots in the application sandbox. Does not read content:// URIs or bypass scoped storage.</summary>
internal static class MobileGameStorage
{
    internal static string Root => ProjectSettings.GlobalizePath("user://game-data/original");

    internal static void Prepare()
    {
        if (!MobileRenderingPolicy.MobilePlatform(OS.GetName())) return;
        try
        {
            Directory.CreateDirectory(Root);
            Directory.CreateDirectory(ProjectSettings.GlobalizePath("user://game-data/remastered"));
            if (string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_ORIGINAL_ROOT")) &&
                string.IsNullOrWhiteSpace(System.Environment.GetEnvironmentVariable("DEEPSEA_ORIGINAL_ROOT")) &&
                Directory.Exists(Path.Combine(Root,"Content","Maps")))
                System.Environment.SetEnvironmentVariable("OPENBIOSHOCK_ORIGINAL_ROOT",Root);
            GD.Print($"[OpenBS mobile storage] sandbox original root={Root}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            GD.PushWarning("OpenBS mobile data folder is unavailable: "+ex.Message);
        }
    }

    internal static string? DefaultRoot(string? detected) =>
        detected ?? (MobileRenderingPolicy.MobilePlatform(OS.GetName()) ? Root : null);
}
