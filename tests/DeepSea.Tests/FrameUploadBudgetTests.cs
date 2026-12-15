using DeepSea.Core;
namespace DeepSea.Tests;

internal static class FrameUploadBudgetTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        const long m = FrameUploadBudget.MiB;
        var budget = new FrameUploadBudget();
        check("obs_upload_fast_frame", budget.BeginFrame(1.0/60, 100*m, 512*m) == 2*m, null);
        check("obs_upload_medium_frame", budget.BeginFrame(1.0/45, 100*m, 512*m) == m, null);
        check("obs_upload_slow_frame", budget.BeginFrame(0.1, 100*m, 512*m) == 0, null);
        check("obs_upload_invalid_frame", budget.BeginFrame(double.NaN, 100*m, 512*m) == 0, null);
        check("obs_upload_vram_headroom", budget.BeginFrame(1.0/60, 512*m-100, 512*m) == 100, null);
        check("obs_upload_vram_pressure", budget.BeginFrame(1.0/60, 512*m, 512*m) == 0, null);
        check("obs_upload_invalid_vram", budget.BeginFrame(1.0/60, double.NaN, 512*m) == 0, null);
        budget.Record(15*m);
        check("obs_upload_total_remaining", budget.BeginFrame(1.0/60, 100*m, 512*m) == m, null);
        budget.Record(m);
        check("obs_upload_total_cap", budget.Finished && budget.SubmittedItems == 2 && budget.BeginFrame(0.01, 0, 512*m) == 0, null);
        var timeout = new FrameUploadBudget();
        for (int i=0; i<FrameUploadBudget.MaxFrames; i++) timeout.BeginFrame(0.1, 0, 512*m);
        check("obs_upload_frame_cap", timeout.Finished, null);
        check("obs_upload_limit_config", FrameUploadBudget.VideoLimit("256") == 256*m && FrameUploadBudget.VideoLimit("-1") == 512*m, null);
        check("obs_mobile_preview_profile", RenderBudget.FromName("mobile-preview").VeryLow && RuntimeTuning.RenderScale(null, "mobile-preview") == 0.5f, null);
    }
}
