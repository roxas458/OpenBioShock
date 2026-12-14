using DeepSea.Core;
using DeepSea.Packages;

namespace DeepSea.Tests;

internal static class EngineAuditTests
{
    private static bool Reject(Action operation)
    {
        try { operation(); return false; }
        catch (InvalidDataException) { return true; }
    }

    internal static void Run(Action<string, bool, string?> check)
    {
        check("obs_reader_negative_position", Reject(() => { var reader = new UnrealReader(new byte[8], -1); reader.ReadByte(); }), null);
        check("obs_reader_overflow", Reject(() => { var reader = new UnrealReader(new byte[8], 4); reader.ReadSpan(int.MaxValue); }), null);
        check("obs_reader_skip_overflow", Reject(() => { var reader = new UnrealReader(new byte[8], 4); reader.Skip(int.MaxValue); }), null);
        check("obs_package_table_negative", Reject(() => UnrealPackage.ValidateTable(-1, 0, 11, 64)), null);
        check("obs_package_table_overflow", Reject(() => UnrealPackage.ValidateTable(int.MaxValue, 0, 28, 64)), null);
        check("obs_package_table_offset", Reject(() => UnrealPackage.ValidateTable(1, 60, 11, 64)), null);
        var queue = new CampaignTransitionQueue();
        queue.BeginWorld();
        long generation = queue.Generation;
        queue.Request(generation, "Next.bsm");
        queue.Dispatch(false);
        long oldTicket = queue.Ticket;
        queue.CancelPending();
        queue.Request(generation, "Next.bsm");
        queue.Dispatch(false);
        check("obs_transition_stale_ticket", !queue.Consume(generation, "Next.bsm", oldTicket), null);
        check("obs_transition_current_ticket", queue.Consume(generation, "Next.bsm", queue.Ticket), null);
        var save = new PlayerSaveState("Fixture.bsm", 1, 2, 3, 0, 0, 75, 50, 1, 2, 3, 4, 0, 0,
            nameof(ActiveWeaponKind.Wrench), [], [], [], [], null, null);
        check("obs_save_negative_inventory", !QuickSaveStore.IsValid(save with { Dollars = -1 }), null);
        check("obs_save_control_char", !QuickSaveStore.IsValid(save with { MapName = "bad\n.bsm" }), null);
        check("obs_save_valid_baseline", QuickSaveStore.IsValid(save), null);
    }
}
