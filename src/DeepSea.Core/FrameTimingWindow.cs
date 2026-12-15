namespace DeepSea.Core;

public readonly record struct FrameTiming(int Count, double MeanMs, double P95Ms, int SlowFrames);

/// <summary>Bounded recent frame-time sample; excludes invalid deltas, retains long hitches.</summary>
public sealed class FrameTimingWindow
{
    private readonly double[] _samples = new double[120];
    private int _count, _next;
    public void Add(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds <= 0) return;
        _samples[_next] = Math.Min(seconds, 60) * 1000;
        _next = (_next + 1) % _samples.Length;
        _count = Math.Min(_samples.Length, _count + 1);
    }
    public void Reset() { _count = 0; _next = 0; }
    public FrameTiming Snapshot()
    {
        if (_count == 0) return default;
        Span<double> sorted = stackalloc double[120];
        _samples.AsSpan(0,_count).CopyTo(sorted);
        var values = sorted[.._count];
        values.Sort();
        double sum=0;
        int slow=0;
        foreach(double value in values) { sum+=value; if(value>33.333) slow++; }
        return new(_count,sum/_count,values[(int)Math.Ceiling(_count*0.95)-1],slow);
    }
}
