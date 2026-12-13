using DeepSea.Core;

namespace DeepSea.Tests;

internal static class InterfaceSaveTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        check("obs_fov_defaults", RuntimeTuning.CameraFov("NaN") == 62 && RuntimeTuning.CameraFov("140") == 90 && RuntimeTuning.CameraFov("20") == 50, null);
        check("obs_frame_limit", RuntimeTuning.FrameLimit("144") == 144 && RuntimeTuning.FrameLimit("-1") == 0, null);
        check("obs_profile_index", RuntimeTuning.ProfileIndex("quality") == 2 && RuntimeTuning.ProfileIndex(null) == 1, null);
        var save = new PlayerSaveState("Fixture.bsm", 1, 2, 3, 0, 0, 75, 50, 1, 2, 3, 4, 0, 0,
            nameof(ActiveWeaponKind.Wrench), [], [], [], [], null, null);
        check("obs_save_rejects_nonfinite", !QuickSaveStore.IsValid(save with { PosX = float.NaN }), null);
        check("obs_save_rejects_external_map", !QuickSaveStore.IsValid(save with { MapName = "../Fixture.bsm" }), null);
        string dir = Directory.CreateTempSubdirectory("obs-save-").FullName;
        try
        {
            string path = Path.Combine(dir, "save.json");
            QuickSaveStore.Write(path, save);
            check("obs_save_first_read", QuickSaveStore.Read(path, out bool recovered)?.Health == 75 && !recovered, null);
            QuickSaveStore.Write(path, save with { Health = 60 });
            check("obs_save_replaced", QuickSaveStore.Read(path, out recovered)?.Health == 60 && !recovered, null);
            File.WriteAllText(path, "{broken");
            check("obs_save_backup_recovery", QuickSaveStore.Read(path, out recovered)?.Health == 75 && recovered, null);
            QuickSaveStore.Write(path, save with { Health = 50 });
            File.Delete(path);
            check("obs_save_preserves_valid_backup", QuickSaveStore.Read(path, out recovered)?.Health == 75 && recovered, null);
            File.WriteAllText(path + ".bak", "null");
            check("obs_save_no_valid_data", QuickSaveStore.Read(path, out recovered) is null && !recovered, null);
        }
        finally { Directory.Delete(dir, recursive: true); }
    }
}
