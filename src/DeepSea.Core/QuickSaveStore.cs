using System.Text.Json;

namespace DeepSea.Core;

/// <summary>Validated, bounded JSON quicksave with atomic replacement and previous valid backup.</summary>
public static class QuickSaveStore
{
    private const long MaxBytes = 64L * 1024 * 1024;
    private static readonly object SaveGate = new();
    private static readonly QuickSaveJsonContext Context = new(new JsonSerializerOptions { WriteIndented = true });

    public static bool IsValid(PlayerSaveState? save) =>
        save is not null && !string.IsNullOrWhiteSpace(save.MapName) &&
        save.MapName.EndsWith(".bsm", StringComparison.OrdinalIgnoreCase) &&
        save.MapName.Length <= 255 && !save.MapName.Any(char.IsControl) &&
        save.MapName.IndexOfAny(['/', '\\', ':', '<', '>', '"', '|', '?', '*']) < 0 &&
        save.MapName == save.MapName.Trim() && save.MapName.Length > 4 &&
        float.IsFinite(save.PosX) && float.IsFinite(save.PosY) && float.IsFinite(save.PosZ) &&
        float.IsFinite(save.Yaw) && float.IsFinite(save.Pitch) &&
        float.IsFinite(save.Health) && float.IsFinite(save.Eve) &&
        save.Health >= 0f && save.Eve >= 0f &&
        save.MedKits >= 0 && save.EveHypos >= 0 && save.Dollars >= 0 && save.Adam >= 0 &&
        save.PistolMag >= 0 && save.PistolReserve >= 0 &&
        save.UnlockedDoors is not null && save.OpenedDoors is not null &&
        save.CollectedPickups is not null && save.TriggeredOnceZones is not null;

    private static PlayerSaveState? ReadValid(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            if (stream.Length == 0 || stream.Length > MaxBytes) return null;
            var save = JsonSerializer.Deserialize(stream, Context.PlayerSaveState);
            return IsValid(save) ? save : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    /// <summary>Read one exact slot without silently substituting its backup.</summary>
    public static PlayerSaveState? ReadExact(string path)
    {
        lock (SaveGate) return ReadValid(path);
    }

    public static PlayerSaveState? Read(string path, out bool recovered)
    {
        lock (SaveGate)
        {
            recovered = false;
            var save = ReadValid(path);
            if (save is not null) return save;
            save = ReadValid(path + ".bak");
            recovered = save is not null;
            return save;
        }
    }

    public static void Write(string path, PlayerSaveState save)
    {
        lock (SaveGate) WriteLocked(path, save);
    }

    private static void WriteLocked(string path, PlayerSaveState save)
    {
        if (!IsValid(save)) throw new InvalidDataException("Invalid quicksave state.");
        path = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string pending = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(pending, FileMode.CreateNew, System.IO.FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, save, Context.PlayerSaveState);
                if (stream.Length > MaxBytes) throw new InvalidDataException("Quicksave exceeds size limit.");
                stream.Flush(flushToDisk: true);
            }
            if (ReadValid(path) is not null)
                File.Replace(pending, path, path + ".bak");
            else
                File.Move(pending, path, overwrite: true);
        }
        finally { File.Delete(pending); }
    }
}
