using DeepSea.Core;
namespace DeepSea.Tests;

internal static class StreamingPreparationTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        var prep = new StreamingPreparation<string>();
        using var release = new ManualResetEventSlim(false);
        check("obs_stage_start", prep.TryStart(() => { release.Wait(); return "map"; }) && prep.Busy, null);
        check("obs_stage_single_flight", !prep.TryStart(() => "other") && !prep.Ready, null);
        bool early = false;
        try { prep.Take(); } catch (InvalidOperationException) { early = true; }
        check("obs_stage_no_early_take", early, null);
        release.Set();
        bool ready = SpinWait.SpinUntil(() => prep.Ready, TimeSpan.FromSeconds(5));
        check("obs_stage_result", ready && prep.Take() == "map" && !prep.Busy, null);
        if (!ready) prep.Abandon();
        check("obs_stage_restart", prep.TryStart(() => throw new InvalidDataException("fixture")), null);
        bool failed = false;
        if (SpinWait.SpinUntil(() => prep.Ready, TimeSpan.FromSeconds(5)))
        {
            try { prep.Take(); } catch (InvalidDataException) { failed = true; }
        }
        check("obs_stage_failure_observed", failed && !prep.Busy, null);
        prep.Abandon();

        const long m = StreamingMemoryPolicy.MiB;
        check("obs_stage_admission", StreamingMemoryPolicy.CanStage(1000*m, 4000*m, 500*m, 5000*m), null);
        check("obs_stage_pressure", !StreamingMemoryPolicy.CanStage(3600*m, 4000*m, 500*m, 5000*m), null);
        check("obs_stage_managed_pressure", !StreamingMemoryPolicy.CanStage(1000*m, 4000*m, 2000*m, 5000*m), null);
        check("obs_stage_unknown_memory", !StreamingMemoryPolicy.CanStage(0, 0, 0, 0), null);
        check("obs_audio_budget_normal", StreamingMemoryPolicy.AudioCacheTarget(1000*m, 4000*m) == 24*m, null);
        check("obs_audio_budget_pressure", StreamingMemoryPolicy.AudioCacheTarget(3600*m, 4000*m) == 12*m, null);
    }
}
