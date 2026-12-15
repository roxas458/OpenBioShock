using DeepSea.Core;
using DeepSea.Packages;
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

    // Android's native chooser may return a content:// URI. Godot FileAccess reads it
    // using the granted access; System.IO is used only after copying to the sandbox.
    internal static async Task<string> ImportArchive(Node owner,string selected,Action<string> progress,CancellationToken cancellationToken=default)
    {
        string parent=ProjectSettings.GlobalizePath("user://game-data/imports");
        Directory.CreateDirectory(parent);
        string id=Guid.NewGuid().ToString("N");
        string temp=Path.Combine(parent,id+".zip");
        string destination=Path.Combine(parent,id);
        try
        {
            using (var source=Godot.FileAccess.Open(selected,Godot.FileAccess.ModeFlags.Read))
            {
                if (source is null) throw new IOException("Cannot read selected archive.");
                using var target=new FileStream(temp,FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.None);
                long total=0;
                while (!source.EofReached())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    byte[] chunk=source.GetBuffer(1024*1024);
                    if (chunk.Length==0) break;
                    if (chunk.Length>MobileArchiveImport.MaxArchiveBytes-total) throw new InvalidDataException("Archive exceeds size limit.");
                    target.Write(chunk,0,chunk.Length); total+=chunk.Length;
                    progress($"Copying archive: {total/1048576} MiB");
                    await owner.ToSignal(owner.GetTree(),SceneTree.SignalName.ProcessFrame);
                }
            }
            progress("Checking and extracting game data...");
            cancellationToken.ThrowIfCancellationRequested();
            return await Task.Run(()=>MobileArchiveImport.Import(temp,destination,cancellationToken),cancellationToken);
        }
        finally { File.Delete(temp); }
    }

    internal static string? DefaultRoot(string? detected) =>
        detected ?? (MobileRenderingPolicy.MobilePlatform(OS.GetName()) ? Root : null);
}
