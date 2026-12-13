// Modified by OpenBioShock, 2026-12-14: path compatibility regression tests.
using DeepSea.Packages;

namespace DeepSea.Tests;

internal static class GamePathsTests
{
    public static void Run(Action<string, bool, string?> check)
    {
        string? savedOriginal = Environment.GetEnvironmentVariable("DEEPSEA_ORIGINAL_ROOT");
        string? savedRemastered = Environment.GetEnvironmentVariable("DEEPSEA_REMASTERED_ROOT");
        string? savedObsOriginal = Environment.GetEnvironmentVariable("OPENBIOSHOCK_ORIGINAL_ROOT");
        string? savedObsRemastered = Environment.GetEnvironmentVariable("OPENBIOSHOCK_REMASTERED_ROOT");
        string fixture = Directory.CreateTempSubdirectory("deepsea-paths-").FullName;
        try
        {
            Environment.SetEnvironmentVariable("OPENBIOSHOCK_ORIGINAL_ROOT", null);
            Environment.SetEnvironmentVariable("OPENBIOSHOCK_REMASTERED_ROOT", null);
            string original = Path.Combine(fixture, "Original");
            string remastered = Path.Combine(fixture, "Texture library");
            Environment.SetEnvironmentVariable("DEEPSEA_ORIGINAL_ROOT", original);
            Environment.SetEnvironmentVariable("DEEPSEA_REMASTERED_ROOT", remastered);

            check("configured_roots_override_discovery_even_when_missing",
                GamePaths.OriginalRoot == original && GamePaths.RemasteredRoot == remastered, null);
            string overrideRoot = Path.Combine(fixture, "Selected installation");
            check("explicit_roots_override_environment",
                GamePaths.FindOriginalRoot(overrideRoot) == overrideRoot && GamePaths.FindRemasteredRoot(overrideRoot) == overrideRoot, null);
            check("original_textures_disable_configured_and_explicit_overlays",
                GamePaths.FindRemasteredRoot(originalTexturesOnly: true) is null &&
                GamePaths.FindRemasteredRoot(overrideRoot, originalTexturesOnly: true) is null, null);

            Environment.SetEnvironmentVariable("OPENBIOSHOCK_ORIGINAL_ROOT", overrideRoot);
            Environment.SetEnvironmentVariable("OPENBIOSHOCK_REMASTERED_ROOT", overrideRoot);
            check("obs_environment_precedes_legacy", GamePaths.OriginalRoot == overrideRoot && GamePaths.RemasteredRoot == overrideRoot, null);
            check("obs_explicit_precedes_environment", GamePaths.FindOriginalRoot(original) == original, null);
            check("obs_original_only_disables_overlay", GamePaths.FindRemasteredRoot(originalTexturesOnly: true) is null, null);
            string maps = Directory.CreateDirectory(Path.Combine(original, "Content", "Maps")).FullName;
            foreach (string name in new[] { "First.BSM", "Second.bsm", "First_int.BSM", "Entry.BSM", "Ignore.txt" })
                File.WriteAllBytes(Path.Combine(maps, name), []);
            check("obs_campaign_discovery_case_and_exclusions", BsmLevelLoader.DiscoverCampaignMaps(original).SequenceEqual(["First.BSM", "Second.bsm"]), null);
            string release = Directory.CreateDirectory(Path.Combine(original, "Builds", "Release")).FullName;
            foreach (string name in new[] { "Upper.U", "Lower.u", "Unrelated.utx" })
                File.WriteAllBytes(Path.Combine(release, name), []);
            var packages = BsmLevelLoader.EnumerateReleasePackages(original)
                .Select(Path.GetFileName).ToHashSet(StringComparer.Ordinal);
            check("release_packages_match_both_extension_cases", packages.SetEquals(["Upper.U", "Lower.u"]),
                string.Join(", ", packages));
        }
        finally
        {
            Environment.SetEnvironmentVariable("DEEPSEA_ORIGINAL_ROOT", savedOriginal);
            Environment.SetEnvironmentVariable("DEEPSEA_REMASTERED_ROOT", savedRemastered);
            Environment.SetEnvironmentVariable("OPENBIOSHOCK_ORIGINAL_ROOT", savedObsOriginal);
            Environment.SetEnvironmentVariable("OPENBIOSHOCK_REMASTERED_ROOT", savedObsRemastered);
            Directory.Delete(fixture, recursive: true);
        }
    }
}
