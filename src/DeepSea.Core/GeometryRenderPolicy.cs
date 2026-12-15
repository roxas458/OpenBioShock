using System.Numerics;

namespace DeepSea.Core;

/// <summary>Render-only policies; never used for collision, actor lifetime or simulation.</summary>
public static class GeometryRenderPolicy
{
    public const int InstanceMinimum = 3;
    public const int InstanceMaximum = 64;
    public static int InstanceMin(bool mobile) => mobile ? 2 : InstanceMinimum;
    public static int FallbackParticles(int amount, bool mobile) => mobile ? Math.Max(1, amount * 2 / 3) : amount;
    public const float InstanceCellMeters = 8f;

    public static bool TryInstanceCell(Vector3 position, float determinant, out (int X, int Y, int Z) cell)
    {
        cell = default;
        if (!float.IsFinite(determinant) || determinant <= 0.000001f ||
            !float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            MathF.Abs(position.X) >= 100000 || MathF.Abs(position.Y) >= 100000 || MathF.Abs(position.Z) >= 100000)
            return false;
        cell = ((int)MathF.Floor(position.X / InstanceCellMeters),
                (int)MathF.Floor(position.Y / InstanceCellMeters),
                (int)MathF.Floor(position.Z / InstanceCellMeters));
        return true;
    }

    // Proposed visual LOD band; not used to remove geometry or alter simulation.
    public static int LodBand(float distance, float radius)
    {
        if (!float.IsFinite(distance) || !float.IsFinite(radius) || distance < 0 || radius <= 0) return 0;
        float relative = distance / radius;
        return relative >= 60 ? 2 : relative >= 30 ? 1 : 0;
    }

    public static bool MobileProfile(string? profile) =>
        string.Equals(profile?.Trim(), "mobile-preview", StringComparison.OrdinalIgnoreCase);

    public static float LocalLightFadeBegin(bool mobile, float ordinary) => mobile ? 18f : ordinary;
    public static float LocalLightFadeLength(bool mobile, float ordinary) => mobile ? 6f : ordinary;
    public static float LocalShadowFade(bool compact, bool extended, bool bypass) =>
        compact && !extended && !bypass ? 12f : 18f;
    public static float PoseRate(bool mobile, float distance) => mobile && distance >= 28f ? 10f : 15f;
}
