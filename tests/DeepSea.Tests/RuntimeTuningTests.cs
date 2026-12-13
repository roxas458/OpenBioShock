using DeepSea.Core;

namespace DeepSea.Tests;

internal static class RuntimeTuningTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        var low = RenderBudget.FromName("performance");
        var medium = RenderBudget.FromName(null);
        var high = RenderBudget.FromName("QUALITY");
        check("obs_performance_budget", low.ShadowedLights == 6 && !low.Reflections && !low.GlobalIllumination, null);
        check("obs_default_budget", medium.ShadowedLights == 12 && medium.ReflectionSteps == 64 && medium.Reflections, null);
        check("obs_quality_budget", high.ShadowedLights == 18 && high.ReflectionSteps == 96, null);
        check("obs_unknown_budget_fallback", RenderBudget.FromName("invalid") == medium, null);
        check("obs_mouse_scale_bounds", RuntimeTuning.MouseScale("0") == 0.1f && RuntimeTuning.MouseScale("99") == 4f, null);
        check("obs_mouse_scale_invalid", RuntimeTuning.MouseScale("NaN") == 1f && RuntimeTuning.MouseScale(null) == 1f, null);
        check("obs_animation_smooth_endpoints", RuntimeTuning.SmoothBlend(-1f) == 0f && RuntimeTuning.SmoothBlend(2f) == 1f, null);
        check("obs_animation_smooth_midpoint", RuntimeTuning.SmoothBlend(0.5f) == 0.5f && RuntimeTuning.SmoothBlend(0.25f) < 0.25f, null);
        check("obs_animation_loop_forward", MathF.Abs(RuntimeTuning.AdvanceLoop(0.75f, 0.5f, 1f, 1f) - 0.25f) < 1e-5f, null);
        check("obs_animation_loop_reverse", MathF.Abs(RuntimeTuning.AdvanceLoop(0.25f, 0.5f, -1f, 1f) - 0.75f) < 1e-5f, null);
        check("obs_animation_loop_large_step", float.IsFinite(RuntimeTuning.AdvanceLoop(0f, float.MaxValue, float.MaxValue, 1f)), null);
        check("obs_animation_loop_invalid", RuntimeTuning.AdvanceLoop(0f, float.NaN, 1f, 1f) == 0f, null);
    }
}
