using System.Globalization;

namespace DeepSea.Core;

/// <summary>OpenBioShock opt-in rendering profiles and bounded input/animation tuning.</summary>
public readonly record struct RenderBudget(int ShadowedLights, int ReflectionSteps, bool AmbientOcclusion, bool ScreenIndirect, bool Reflections, bool GlobalIllumination)
{
    public static RenderBudget FromName(string? name) => name?.Trim().ToLowerInvariant() switch
    {
        "very-low" or "mobile-preview" => new(0, 16, false, false, false, false),
        "performance" => new(6, 32, true, false, false, false),
        "quality" => new(18, 96, true, true, true, true),
        _ => new(12, 64, true, true, true, true)
    };

    public bool VeryLow => ShadowedLights == 0;
    public bool LimitedRenderer { get; init; }
    public bool VolumetricFog => !VeryLow && !LimitedRenderer;
    public bool Bloom => !VeryLow;
    public static RenderBudget Current => ForBackend(Environment.GetEnvironmentVariable("OPENBIOSHOCK_RENDER_PROFILE"),
        Environment.GetEnvironmentVariable("OPENBIOSHOCK_ACTIVE_RENDERER"),
        Environment.GetEnvironmentVariable("OPENBIOSHOCK_SAFE_GRAPHICS") == "1");
    public static RenderBudget ForBackend(string? profile, string? renderer, bool safeGraphics = false)
    {
        var budget = FromName(profile);
        return (safeGraphics || MobileRenderingPolicy.LimitedBackend(renderer)) ? budget with
        {
            AmbientOcclusion = false, ScreenIndirect = false, Reflections = false, GlobalIllumination = false,
            ShadowedLights = Math.Min(budget.ShadowedLights, 4), LimitedRenderer = true
        } : budget;
    }
}

public static class RuntimeTuning
{
    public static float MouseScale(string? value) =>
        float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float scale) && float.IsFinite(scale)
            ? Math.Clamp(scale, 0.1f, 4f) : 1f;

    public static float CameraFov(string? value) =>
        float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float fov) && float.IsFinite(fov)
            ? Math.Clamp(fov, 50f, 90f) : 62f;

    public static int FrameLimit(string? value) => int.TryParse(value, out int limit) && limit is 0 or 30 or 60 or 120 or 144 ? limit : 0;

    public static int ProfileIndex(string? value) => value?.Trim().ToLowerInvariant() switch { "performance" => 0, "quality" => 2, "very-low" => 3, "mobile-preview" => 4, _ => 1 };

    public static int ScaleIndex(string? value) => value switch { "100" => 1, "85" => 2, "70" => 3, "50" => 4, "adaptive" => 5, _ => 0 };

    public static float RenderScale(string? value, string? profile) => ScaleIndex(value) switch
    {
        1 => 1f, 2 => 0.85f, 3 => 0.7f, 4 => 0.5f,
        5 => RenderBudget.FromName(profile).VeryLow || ProfileIndex(profile) == 0 ? 0.85f : 1f,
        _ => RenderBudget.FromName(profile).VeryLow ? 0.5f : ProfileIndex(profile) == 0 ? 0.85f : 1f
    };

    public static float SmoothBlend(float progress)
    {
        if (!float.IsFinite(progress)) return 0f;
        float t = Math.Clamp(progress, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    public static float AdvanceLoop(float time, float delta, float rate, float duration)
    {
        if (!float.IsFinite(duration) || duration <= 0f) return 0f;
        if (!float.IsFinite(time) || !float.IsFinite(delta) || !float.IsFinite(rate)) return 0f;
        double next = ((double)time + (double)delta * rate) % duration;
        if (next < 0d) next += duration;
        return (float)next >= duration ? 0f : (float)next;
    }
}
