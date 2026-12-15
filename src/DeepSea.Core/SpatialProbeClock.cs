namespace DeepSea.Core;

/// <summary>First probe immediately; subsequent probes at most about 10 Hz. Smoothing remains per frame.</summary>
public sealed class SpatialProbeClock
{
    private float _remaining;
    public void Reset()=>_remaining=0;
    public bool ShouldProbe(float seconds)
    {
        if(!float.IsFinite(seconds)||seconds<0) return false;
        _remaining-=seconds;
        if(_remaining>0.00001f) return false;
        _remaining=0.1f;
        return true;
    }
}
