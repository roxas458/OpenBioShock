using DeepSea.Core;
using System.Numerics;

namespace DeepSea.Tests;

internal static class CampaignReliabilityTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        var queue = new CampaignTransitionQueue();
        queue.BeginWorld();
        long first = queue.Generation;
        check("obs_transition_accept", queue.Request(first, "Next.bsm"), null);
        check("obs_transition_duplicate", !queue.Request(first, "Other.bsm"), null);
        check("obs_transition_fade_wait", queue.Dispatch(true) is null, null);
        check("obs_transition_dispatch_once", queue.Dispatch(false) == "Next.bsm" && queue.Dispatch(false) is null, null);
        check("obs_transition_wrong_target", !queue.Consume(first, "Other.bsm"), null);
        check("obs_transition_consume", queue.Consume(first, "Next.bsm") && !queue.Consume(first, "Next.bsm"), null);
        queue.BeginWorld();
        check("obs_transition_old_generation", !queue.Request(first, "Old.bsm") && !queue.Consume(first, "Next.bsm"), null);
        check("obs_transition_new_generation", queue.Request(queue.Generation, "New.bsm"), null);

        var npc = new EnemyAiUnit("fixture", EnemyArchetype.Splicer, Vector3.Zero, 0f);
        npc.Step(float.NaN, Vector3.One, false, null);
        npc.Step(-1f, Vector3.One, false, null);
        npc.Step(0.1f, new Vector3(float.NaN, 0, 0), false, null);
        npc.SnapFloorY(float.NaN);
        check("obs_npc_invalid_updates_preserve_position", npc.Position == Vector3.Zero && npc.State == EnemyBehaviorState.Patrol, null);

        var graph = new PathNodeNavGraph([Vector3.Zero, new Vector3(3, 0, 0), new Vector3(6, 0, 0)], 3.1f);
        check("obs_nav_connected_path", graph.FindPath(0, 2).SequenceEqual([1, 2]), null);
        check("obs_nav_budget_bound", graph.FindPath(0, 2, 1).Count == 0, null);
    }
}
