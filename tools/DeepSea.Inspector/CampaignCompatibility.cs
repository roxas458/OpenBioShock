// OpenBioShock campaign compatibility diagnostics, 2026-12-14.
using System.Text.Json;
using DeepSea.Core;
using DeepSea.Packages;

namespace DeepSea.Inspector;

internal static class CampaignCompatibility
{
    internal static int Run(string root, bool decodeTextures, bool strictScripts = false)
    {
        string? error = InstallPreflight.CheckOriginal(root);
        if (error is not null) { Console.Error.WriteLine(error); return 1; }
        var maps = BsmLevelLoader.DiscoverCampaignMaps(root);
        var results = new List<object>();
        int failures = 0;
        int unsupportedTotal = 0;
        BulkTextureCatalog? textures = decodeTextures
            ? new BulkTextureCatalog(Path.Combine(root, "Content", "BulkContent", "Catalog.bdc"))
            : null;
        foreach (string map in maps)
        {
            try
            {
                var level = BsmLevelLoader.LoadMap(Path.Combine(root, "Content", "Maps", map),
                    textures, null, decodeTextures: decodeTextures);
                var actions = level.ScriptGraph.Nodes.Where(n => n.ClassName.StartsWith("Action", StringComparison.OrdinalIgnoreCase)).ToArray();
                var unsupported = actions.Where(n => !LevelScriptRuntime.SupportsAction(n.ClassName))
                    .GroupBy(n => n.ClassName, StringComparer.OrdinalIgnoreCase)
                    .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new { Action = g.Key, Count = g.Count() }).ToArray();
                unsupportedTotal += unsupported.Sum(x => x.Count);
                results.Add(new {
                    Map = map, Status = "parsed", level.Stats.LoadMilliseconds,
                    BspSurfaces = level.BspSurfaces.Count, StaticMeshes = level.StaticMeshes.Count,
                    SkeletalMeshes = level.SkeletalMeshes.Count, Materials = level.Materials.Count,
                    DecodedTextures = level.Textures.Count, SoundZones = level.SoundZones.Count,
                    PlayerStarts = level.PlayerStarts.Count, Scripts = level.ScriptGraph.Scripts.Count,
                    Actions = actions.Length, SupportedActions = actions.Count(n => LevelScriptRuntime.SupportsAction(n.ClassName)),
                    UnsupportedActionCount = actions.Count(n => !LevelScriptRuntime.SupportsAction(n.ClassName)), UnsupportedActions = unsupported
                });
            }
            catch (Exception ex) when (ex is not OutOfMemoryException and not OperationCanceledException)
            {
                failures++;
                results.Add(new { Map = map, Status = "failed", ErrorType = ex.GetType().Name });
            }
        }
        Console.WriteLine(JsonSerializer.Serialize(new {
            Mode = decodeTextures ? "original-textures" : "geometry-and-script",
            ExpectedMaps = 15, DiscoveredMaps = maps.Count, ParsedMaps = maps.Count - failures,
            FailedMaps = failures, CompleteInventory = maps.Count == 15, UnsupportedActionTotal = unsupportedTotal, StrictScripts = strictScripts, Results = results,
            Note = "Static loading and action coverage only; not a playthrough or rendering test."
        }, new JsonSerializerOptions { WriteIndented = true }));
        return failures == 0 && maps.Count == 15 && (!strictScripts || unsupportedTotal == 0) ? 0 : 1;
    }
}
