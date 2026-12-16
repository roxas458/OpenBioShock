namespace DeepSea.Core;

/// <summary>Conservative initial iOS settings, intended for A15-class devices; not a benchmark.</summary>
public static class IosPreviewPolicy
{
    public static bool IsIos(string? platform) => string.Equals(platform,"iOS",StringComparison.OrdinalIgnoreCase);
    public static string DefaultScale(string? platform) => IsIos(platform) ? "adaptive" : "auto";
    public static int FrameCap(string? platform,int requested,bool deterministic) =>
        IsIos(platform) && !deterministic && requested==0 ? 30 : requested;
    public static bool AllowSdfgi(bool requested,RenderBudget budget) => requested && budget.GlobalIllumination && !budget.LimitedRenderer;
    public static bool AllowWarmup(bool requested,string? platform) => requested && !IsIos(platform);
}
