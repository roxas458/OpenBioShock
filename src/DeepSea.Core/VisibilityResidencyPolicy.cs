using System.Numerics;

namespace DeepSea.Core;

/// <summary>Conservative exact-triangle occluder input; never enlarge a render surface.</summary>
public static class VisibilityResidencyPolicy
{
    public const int MaxOccluderTriangles = 2048;
    public static bool ValidTriangle(Vector3 a, Vector3 b, Vector3 c)
    {
        static bool Valid(Vector3 p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z) &&
            Math.Abs(p.X) < 100000 && Math.Abs(p.Y) < 100000 && Math.Abs(p.Z) < 100000;
        if (!Valid(a) || !Valid(b) || !Valid(c)) return false;
        float areaSquared = Vector3.Cross(b-a,c-a).LengthSquared();
        return float.IsFinite(areaSquared) && areaSquared >= 0.01f;
    }

    // Select once per material factory. Never replace a live texture referenced by a material.
    public static int MipLimit(bool veryLow, bool adaptive, double estimatedVideoBytes, long targetBytes)
    {
        if (!veryLow) return 0;
        if (!adaptive || !double.IsFinite(estimatedVideoBytes) || estimatedVideoBytes <= 0 || targetBytes <= 0)
            return 512;
        return estimatedVideoBytes >= targetBytes * 0.85 ? 256 : 512;
    }

    public static float BspCellSize(bool fine) => fine ? 8f : 12f;
}

/// <summary>Tracks only speculative cache references, not the actual GPU resource lifetime.</summary>
public sealed class SpeculativeTextureResidency
{
    private readonly HashSet<int> _unclaimed = new();
    public void Mark(int key) => _unclaimed.Add(key);
    public void Claim(int key) => _unclaimed.Remove(key);
    public int[] Drain()
    {
        int[] keys = _unclaimed.ToArray();
        _unclaimed.Clear();
        return keys;
    }
}
