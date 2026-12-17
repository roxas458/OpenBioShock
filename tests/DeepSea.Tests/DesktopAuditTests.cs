using DeepSea.Core;
using DeepSea.Packages;
using System.Numerics;

namespace DeepSea.Tests;

internal static class DesktopAuditTests
{
    private static bool Reject(Action operation)
    {
        try { operation(); return false; }
        catch (InvalidDataException) { return true; }
    }

    internal static void Run(Action<string,bool,string?> check)
    {
        check("obs_desktop_compact_overflow", Reject(() => { var r=new UnrealReader(new byte[]{0x40,0xff,0xff,0xff,0x7f}); r.ReadCompactIndex(); }), null);
        check("obs_desktop_compact_extra_continuation", Reject(() => { var r=new UnrealReader(new byte[]{0x40,0x80,0x80,0x80,0x80}); r.ReadCompactIndex(); }), null);
        var max=new UnrealReader(new byte[]{0x7f,0xff,0xff,0xff,0x0f});
        check("obs_desktop_compact_max", max.ReadCompactIndex()==int.MaxValue, null);
        var min=new UnrealReader(new byte[]{0xc0,0x80,0x80,0x80,0x10});
        check("obs_desktop_compact_min", min.ReadCompactIndex()==int.MinValue, null);
        check("obs_desktop_table_empty", UnrealPackage.TableReadLength(0,int.MaxValue,31)==0,null);
        check("obs_desktop_table_no_padding", UnrealPackage.TableReadLength(1,1000000,31)==31,null);
        check("obs_desktop_table_budget", UnrealPackage.TableReadLength(1_000_000,int.MaxValue,8205)==128*1024*1024,null);
        check("obs_desktop_table_count", Reject(() => UnrealPackage.ValidateTable(1_000_001,0,11,int.MaxValue)),null);

        var prep=new StreamingPreparation<string>();
        using var release=new ManualResetEventSlim(false);
        bool began=prep.TryStart(() => { release.Wait(); return "old"; });
        prep.Abandon();
        check("obs_desktop_retired_blocks_overlap",began && prep.Busy && !prep.Ready && !prep.TryStart(() => "new"),null);
        release.Set();
        bool retired=SpinWait.SpinUntil(() => !prep.Busy,TimeSpan.FromSeconds(5));
        check("obs_desktop_retired_releases",retired && prep.TryStart(() => "new"),null);
        bool ready=SpinWait.SpinUntil(() => prep.Ready,TimeSpan.FromSeconds(5));
        check("obs_desktop_retired_not_consumed",ready && prep.Take()=="new",null);
        prep.Abandon();

        check("obs_desktop_script_nan_deadline",ScriptRuntimeGuards.DueTime(2,double.NaN)==2,null);
        check("obs_desktop_script_negative_deadline",ScriptRuntimeGuards.DueTime(2,-5)==2,null);
        check("obs_desktop_script_infinite_deadline",ScriptRuntimeGuards.DueTime(2,double.PositiveInfinity)==double.MaxValue,null);
        check("obs_desktop_script_dependency_cycle",!ScriptRuntimeGuards.CanWaitFor(1,2,id=>id==2?3:2),null);
        check("obs_desktop_script_dependency_parent",!ScriptRuntimeGuards.CanWaitFor(1,2,_=>1),null);
        check("obs_desktop_script_dependency_acyclic",ScriptRuntimeGuards.CanWaitFor(1,2,id=>id==2?3:null),null);
        var npc=new EnemyAiUnit("fixture",EnemyArchetype.Splicer,new Vector3(float.NaN,0,0),float.NaN);
        check("obs_desktop_npc_invalid_spawn",npc.Position==Vector3.Zero && npc.YawRadians==0,null);
        npc.Teleport(new Vector3(1,2,3),float.NaN);
        npc.Teleport(new Vector3(float.PositiveInfinity,2,3));
        check("obs_desktop_npc_invalid_teleport",npc.Position==new Vector3(1,2,3) && npc.YawRadians==0,null);
        npc.SetScriptedMoveGoal(new Vector3(float.NaN,0,0),false,false);
        check("obs_desktop_npc_invalid_goal",!npc.HasScriptedMoveGoal,null);
        var safe=RenderBudget.ForBackend("quality","forward_plus",true);
        check("obs_desktop_safe_graphics",safe.LimitedRenderer && !safe.GlobalIllumination && !safe.Reflections &&
            !safe.VolumetricFog && !safe.AmbientOcclusion && !safe.ScreenIndirect && safe.ShadowedLights<=4,null);
        check("obs_desktop_graphics_normal",RenderBudget.ForBackend("quality","forward_plus").GlobalIllumination,null);
        var save=new PlayerSaveState("Fixture.bsm",1,2,3,0,0,75,50,1,2,3,4,0,0,
            nameof(ActiveWeaponKind.Wrench),[],[],[],[],null,null);
        check("obs_desktop_save_invalid_windows_name",!QuickSaveStore.IsValid(save with { MapName="bad?.bsm" }),null);
        check("obs_desktop_save_empty_basename",!QuickSaveStore.IsValid(save with { MapName=".bsm" }),null);
        string dir=Directory.CreateTempSubdirectory("obs-desktop-save-").FullName;
        try
        {
            string path=Path.Combine(dir,"save.json");
            QuickSaveStore.Write(path,save);
            Parallel.For(0,4,i=>QuickSaveStore.Write(path,save with { Health=50+i }));
            var current=QuickSaveStore.Read(path,out bool recovered);
            check("obs_desktop_save_parallel_valid",current is not null && !recovered && current.Health>=50 && current.Health<=53,null);
            check("obs_desktop_save_parallel_backup",QuickSaveStore.Read(path+".bak",out recovered) is not null && !recovered,null);
            check("obs_desktop_save_no_pending_files",!Directory.EnumerateFiles(dir,"*.tmp").Any(),null);
        }
        finally { Directory.Delete(dir,true); }
    }
}
