namespace DeepSea.Core;

/// <summary>Single-owner cache. Evicted reference-counted resources may still be used by callers.</summary>
public sealed class WeightedLru<T>(int maxEntries, long maxWeight) where T : class
{
    private readonly Dictionary<string,(T Value,long Weight, LinkedListNode<string> Node)> _items = new(StringComparer.OrdinalIgnoreCase);
    private readonly LinkedList<string> _order = new();
    public int Count => _items.Count;
    public long Weight { get; private set; }
    public long Hits { get; private set; }
    public long Misses { get; private set; }
    public long Evictions { get; private set; }
    public IEnumerable<T> Values => _items.Values.Select(item => item.Value);
    public bool TryGetValue(string key, out T value)
    {
        if (_items.TryGetValue(key,out var item))
        {
            _order.Remove(item.Node);
            _order.AddFirst(item.Node);
            Hits++;
            value=item.Value;
            return true;
        }
        Misses++;
        value=null!;
        return false;
    }
    public void Put(string key,T value,long weight)
    {
        if (_items.Remove(key,out var old))
        {
            _order.Remove(old.Node);
            Weight-=old.Weight;
        }
        if(weight<0 || weight>maxWeight || maxEntries<=0) return;
        while (_items.Count>=maxEntries || Weight>maxWeight-weight)
        {
            string last=_order.Last!.Value;
            Weight-=_items[last].Weight;
            _items.Remove(last);
            _order.RemoveLast();
            Evictions++;
        }
        _items.Add(key,(value,weight,_order.AddFirst(key)));
        Weight+=weight;
    }
    /// <summary>Release least recently used references without disposing resources held by callers.</summary>
    public void TrimToWeight(long targetWeight)
    {
        if (targetWeight < 0) throw new ArgumentOutOfRangeException(nameof(targetWeight));
        while (_order.Last is { } node && Weight > targetWeight)
        {
            Weight -= _items[node.Value].Weight;
            _items.Remove(node.Value);
            _order.RemoveLast();
            Evictions++;
        }
    }
    public void Clear() { _items.Clear(); _order.Clear(); Weight=0; }
}
