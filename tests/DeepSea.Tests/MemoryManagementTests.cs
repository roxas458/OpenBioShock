using DeepSea.Core;
using DeepSea.Packages;

namespace DeepSea.Tests;

internal static class MemoryManagementTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        int[] p = [10, 11, 12, 13, 14, 15, 16, 17];
        int[] n = p.Select(x => -x).ToArray();
        int[] uv = p.Select(x => x * 2).ToArray();
        int[] ix = [7, 2, 4, 4, 2, 7];
        bool ok = RenderSectionCompaction.TryCompact(p, n, uv, ix, out var mesh);
        check("obs_compact_vertex_count", ok && mesh.Positions.Length == 3, null);
        check("obs_compact_triangle_order", ix.Select(i => p[i]).SequenceEqual(mesh.Indices.Select(i => mesh.Positions[i])), null);
        check("obs_compact_attributes", ix.Select(i => n[i]).SequenceEqual(mesh.Indices.Select(i => mesh.Normals[i])) &&
            ix.Select(i => uv[i]).SequenceEqual(mesh.Indices.Select(i => mesh.Uvs[i])), null);
        check("obs_compact_source_unchanged", ix.SequenceEqual(new[] { 7, 2, 4, 4, 2, 7 }), null);
        check("obs_compact_invalid_index", !RenderSectionCompaction.TryCompact(p, n, uv, new[] { -1, 0, 1 }, out var bad) && ReferenceEquals(bad.Positions, p), null);
        check("obs_compact_mismatch", !RenderSectionCompaction.TryCompact(p, Array.Empty<int>(), uv, ix, out _), null);
        check("obs_compact_dense_fallback", !RenderSectionCompaction.TryCompact(p, n, uv, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 0 }, out var dense) && ReferenceEquals(dense.Positions, p), null);

        var cache = new BoundedChunkCache(4);
        var original = cache.GetOrAdd(1, _ => new byte[] { 1 });
        cache.Clear();
        check("obs_chunk_trim", cache.Count == 0 && original[0] == 1, null);
        var raced = cache.GetOrAdd(2, _ => { cache.Clear(); return new byte[] { 2 }; });
        check("obs_chunk_trim_generation", raced[0] == 2 && cache.Count == 0, null);
        check("obs_chunk_after_trim", cache.GetOrAdd(2, _ => new byte[] { 3 })[0] == 3 && cache.Count == 1, null);

        var lru = new WeightedLru<string>(4, 20);
        lru.Put("a", "A", 5); lru.Put("b", "B", 5); lru.Put("c", "C", 5);
        lru.TryGetValue("a", out _);
        lru.TrimToWeight(10);
        check("obs_weight_trim_lru", lru.Count == 2 && lru.Weight == 10 && !lru.TryGetValue("b", out _) && lru.TryGetValue("a", out _), null);
        lru.TrimToWeight(0);
        check("obs_weight_trim_zero", lru.Count == 0 && lru.Weight == 0 && lru.Evictions == 3, null);
    }
}
