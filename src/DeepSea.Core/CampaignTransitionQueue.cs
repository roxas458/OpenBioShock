namespace DeepSea.Core;

/// <summary>At most one pending campaign transition per active world generation.</summary>
public sealed class CampaignTransitionQueue
{
    private string? _pending;
    private bool _dispatched;
    public long Generation { get; private set; }
    public long Ticket { get; private set; }

    public void CancelPending()
    {
        Ticket++;
        _pending = null;
        _dispatched = false;
    }

    public void BeginWorld()
    {
        Generation++;
        CancelPending();
    }

    public bool Request(long generation, string? destination)
    {
        if (generation != Generation || _pending is not null || _dispatched ||
            string.IsNullOrWhiteSpace(destination)) return false;
        Ticket++;
        _pending = destination;
        return true;
    }

    public string? Dispatch(bool fadeActive)
    {
        if (fadeActive || _dispatched || _pending is null) return null;
        _dispatched = true;
        return _pending;
    }

    public bool Consume(long generation, string destination, long? ticket = null)
    {
        if (generation != Generation || (ticket.HasValue && ticket.Value != Ticket) || !_dispatched ||
            !string.Equals(_pending, destination, StringComparison.Ordinal)) return false;
        _pending = null;
        _dispatched = false;
        return true;
    }
}
