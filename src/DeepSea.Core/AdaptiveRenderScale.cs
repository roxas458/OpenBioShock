namespace DeepSea.Core;

/// <summary>Slow, hysteretic resolution controller. No simulation or camera changes.</summary>
public sealed class AdaptiveRenderScale
{
    private static readonly float[] Scales = [1f, 0.85f, 0.7f, 0.5f];
    private readonly int _ceiling;
    private readonly double _targetSeconds;
    private int _index, _samples, _slowWindows, _fastWindows;
    private double _elapsed;
    public float Scale => Scales[_index];

    public AdaptiveRenderScale(bool lowProfile, int frameLimit)
    {
        _ceiling = lowProfile ? 1 : 0;
        _index = _ceiling;
        _targetSeconds = 1.0 / (frameLimit == 30 ? 30 : 60);
    }

    public void ResetEvidence()
    {
        _elapsed = 0;
        _samples = _slowWindows = _fastWindows = 0;
    }

    public bool Observe(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds <= 0 || seconds > 0.25)
        {
            ResetEvidence();
            return false;
        }
        _elapsed += seconds;
        _samples++;
        if (_elapsed < 1) return false;
        double mean = _elapsed / _samples;
        _elapsed = 0;
        _samples = 0;
        if (mean > _targetSeconds * 1.12)
        {
            _slowWindows++;
            _fastWindows = 0;
        }
        else if (mean <= _targetSeconds * 1.02)
        {
            _fastWindows++;
            _slowWindows = 0;
        }
        else
        {
            _slowWindows = _fastWindows = 0;
        }
        if (_slowWindows >= 2 && _index < Scales.Length - 1)
        {
            _index++;
            ResetEvidence();
            return true;
        }
        if (_fastWindows >= 4 && _index > _ceiling)
        {
            _index--;
            ResetEvidence();
            return true;
        }
        return false;
    }
}
