using DeepSea.Packages;

namespace DeepSea.Tests;

internal static class ResourceCacheTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        var cache = new BoundedChunkCache(2);
        int reads = 0;
        byte[] Decode(int key) { reads++; return [(byte)key]; }
        var first = cache.GetOrAdd(1, Decode);
        cache.GetOrAdd(2, Decode);
        check("obs_chunk_cache_hit", ReferenceEquals(first, cache.GetOrAdd(1, Decode)) && reads == 2, null);
        cache.GetOrAdd(3, Decode);
        check("obs_chunk_cache_lru", cache.Count == 2 && ReferenceEquals(first, cache.GetOrAdd(1, Decode)), null);
        cache.GetOrAdd(2, Decode);
        check("obs_chunk_cache_eviction", reads == 4 && cache.Count == 2, null);
        bool failed = false;
        try { cache.GetOrAdd(9, _ => throw new InvalidDataException()); }
        catch (InvalidDataException) { failed = true; }
        check("obs_chunk_cache_failure_not_retained", failed && cache.Count == 2, null);
        var parallel = new BoundedChunkCache(8);
        var results = new byte[100];
        Parallel.For(0, results.Length, i => results[i] = parallel.GetOrAdd(i % 16, key => [(byte)key])[0]);
        check("obs_chunk_cache_concurrency", parallel.Count <= 8 && results.Select((value, i) => value == i % 16).All(x => x), null);
    }
}
