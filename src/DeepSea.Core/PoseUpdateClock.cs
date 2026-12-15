namespace DeepSea.Core;

/// <summary>Visual-only pacing. Never changes the animation clock or AI time step.</summary>
public sealed class PoseUpdateClock
{
    private float _elapsed;
    private bool _reduced;
    public bool ShouldSample(float dt, bool reduced)
    {
        if (!reduced || !_reduced)
        {
            _elapsed = 0;
            _reduced = reduced;
            return true;
        }
        if (!float.IsFinite(dt) || dt <= 0) return false;
        _elapsed += dt;
        if (_elapsed < 1f/15f) return false;
        _elapsed = 0;
        return true;
    }
}
