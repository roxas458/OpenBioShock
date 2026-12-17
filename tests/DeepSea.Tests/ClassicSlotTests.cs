using DeepSea.Core;

namespace DeepSea.Tests;

internal static class ClassicSlotTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        var dir=Directory.CreateTempSubdirectory("obs-slots-").FullName;
        try
        {
            var save=new PlayerSaveState("Fixture.bsm",1,2,3,0,0,75,50,1,2,3,4,0,0,
                nameof(ActiveWeaponKind.Wrench),[],[],[],[],null,null);
            check("obs_slots_legacy_name",Path.GetFileName(ClassicSaveSlots.FilePath(dir,0))=="quicksave.json",null);
            bool rejected=false;
            try{ClassicSaveSlots.FilePath(dir,4);}catch(ArgumentOutOfRangeException){rejected=true;}
            check("obs_slots_bound",rejected,null);
            check("obs_slots_empty",ClassicSaveSlots.List(dir).Count==0,null);
            ClassicSaveSlots.Write(dir,0,save);
            ClassicSaveSlots.Write(dir,1,save with {Health=60});
            ClassicSaveSlots.Write(dir,1,save with {Health=50});
            check("obs_slots_independent",ClassicSaveSlots.Read(dir,0)?.Health==75 && ClassicSaveSlots.Read(dir,1)?.Health==50,null);
            check("obs_slots_backup",ClassicSaveSlots.Read(dir,1,true)?.Health==60,null);
            File.SetLastWriteTimeUtc(ClassicSaveSlots.FilePath(dir,0),DateTime.UtcNow.AddMinutes(-5));
            check("obs_slots_recent_order",ClassicSaveSlots.List(dir).First().Slot==1,null);
            File.WriteAllText(ClassicSaveSlots.FilePath(dir,1),"{bad");
            check("obs_slots_recovery_list",ClassicSaveSlots.List(dir).Any(e=>e.Slot==1 && e.Backup),null);
            check("obs_slots_exact_primary",ClassicSaveSlots.Read(dir,1) is null,null);
        }
        finally {Directory.Delete(dir,true);}
    }
}
