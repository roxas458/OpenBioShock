namespace DeepSea.Packages;

/// <summary>Thread-safe bounded LRU for immutable decoded package chunks.</summary>
internal sealed class BoundedChunkCache(int capacity)
{
    private readonly int _capacity = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
    private readonly object _gate = new();
    private readonly LinkedList<int> _recent = new();
    private readonly Dictionary<int, (byte[] Data, LinkedListNode<int> Node)> _entries = new();

    internal int Count { get { lock (_gate) return _entries.Count; } }

    internal byte[] GetOrAdd(int key, Func<int, byte[]> decode)
    {
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var hit))
            {
                _recent.Remove(hit.Node);
                _recent.AddFirst(hit.Node);
                return hit.Data;
            }
        }
        // Independent chunks can decode concurrently. A racing miss may decode twice.
        byte[] data = decode(key);
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var hit))
            {
                _recent.Remove(hit.Node);
                _recent.AddFirst(hit.Node);
                return hit.Data;
            }
            _entries.Add(key, (data, _recent.AddFirst(key)));
            if (_entries.Count > _capacity)
            {
                int oldest = _recent.Last!.Value;
                _recent.RemoveLast();
                _entries.Remove(oldest);
            }
            return data;
        }
    }
}
