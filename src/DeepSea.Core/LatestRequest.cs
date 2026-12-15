namespace DeepSea.Core;

/// <summary>Rejects asynchronous results that finish after a newer request.</summary>
public sealed class LatestRequest<T> where T : notnull
{
    private readonly Dictionary<T,long> _latest=new();
    private long _sequence;
    public long Begin(T key) { long ticket=++_sequence; _latest[key]=ticket; return ticket; }
    public bool IsCurrent(T key,long ticket) => _latest.TryGetValue(key,out long current) && current==ticket;
    public void Clear() => _latest.Clear();
}
