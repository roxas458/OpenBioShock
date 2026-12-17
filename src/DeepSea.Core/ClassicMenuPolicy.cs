namespace DeepSea.Core;

/// <summary>Shared startup and save compatibility decisions for the classic menu.</summary>
public static class ClassicMenuPolicy
{
    public const string NewGameMap = "0-Lighthouse.bsm";

    public static float Volume(float value) => float.IsFinite(value) ? Math.Clamp(value, 0f, 1f) : 1f;
    public static float EffectiveVolume(float preference, float sceneFade) => Volume(preference)*Volume(sceneFade);
    public static bool IsMenuMusicName(string name) =>
        name.Equals("mainmenu",StringComparison.OrdinalIgnoreCase) ||
        name.Equals("main_menu",StringComparison.OrdinalIgnoreCase) ||
        name.Equals("menu_music",StringComparison.OrdinalIgnoreCase) ||
        name.Equals("mainmenu_music",StringComparison.OrdinalIgnoreCase) ||
        name.Equals("main_menu_music",StringComparison.OrdinalIgnoreCase);

    public static string? FindMap(IEnumerable<string> installedMaps, string? requested)
    {
        if (string.IsNullOrWhiteSpace(requested)) return null;
        return installedMaps.FirstOrDefault(name => string.Equals(name, requested, StringComparison.OrdinalIgnoreCase));
    }

    public static bool CanRestore(PlayerSaveState? save, IEnumerable<string> installedMaps,
        string modSignature, bool hasActiveMods) =>
        QuickSaveStore.IsValid(save) && save is not null &&
        FindMap(installedMaps, save.MapName) is not null &&
        (save.OpenBsModSignature is string signature ? signature == modSignature : !hasActiveMods);
}
