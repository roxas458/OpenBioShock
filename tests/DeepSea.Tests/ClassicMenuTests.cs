using DeepSea.Core;

namespace DeepSea.Tests;

internal static class ClassicMenuTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        string[] maps=["0-Lighthouse.bsm","1-Welcome.bsm"];
        var save=new PlayerSaveState("1-Welcome.bsm",1,2,3,0,0,75,50,1,2,3,4,0,0,
            nameof(ActiveWeaponKind.Wrench),[],[],[],[],null,null);
        check("obs_classic_new_game_start",ClassicMenuPolicy.NewGameMap=="0-Lighthouse.bsm",null);
        check("obs_classic_map_case",ClassicMenuPolicy.FindMap(maps,"0-lighthouse.BSM")==maps[0],null);
        check("obs_classic_missing_map",ClassicMenuPolicy.FindMap(maps,"missing.bsm") is null,null);
        check("obs_classic_legacy_no_mods",ClassicMenuPolicy.CanRestore(save,maps,"none",false),null);
        check("obs_classic_legacy_mods_rejected",!ClassicMenuPolicy.CanRestore(save,maps,"mod",true),null);
        check("obs_classic_mod_signature",ClassicMenuPolicy.CanRestore(save with { OpenBsModSignature="mod" },maps,"mod",true),null);
        check("obs_classic_mismatched_mod_signature",!ClassicMenuPolicy.CanRestore(save with { OpenBsModSignature="mod" },maps,"other",true),null);
        check("obs_classic_missing_saved_map",!ClassicMenuPolicy.CanRestore(save with { MapName="missing.bsm" },maps,"none",false),null);
        check("obs_classic_invalid_save",!ClassicMenuPolicy.CanRestore(save with { PosX=float.NaN },maps,"none",false),null);
        string dir=Directory.CreateTempSubdirectory("obs-menu-save-").FullName;
        try
        {
            string path=Path.Combine(dir,"save.json");
            QuickSaveStore.Write(path,save);
            QuickSaveStore.Write(path,save with { Health=50 });
            check("obs_classic_exact_primary",QuickSaveStore.ReadExact(path)?.Health==50,null);
            check("obs_classic_exact_backup",QuickSaveStore.ReadExact(path+".bak")?.Health==75,null);
            File.WriteAllText(path,"{bad");
            check("obs_classic_exact_no_fallback",QuickSaveStore.ReadExact(path) is null && QuickSaveStore.Read(path,out bool recovered)?.Health==75 && recovered,null);
        }
        finally { Directory.Delete(dir,true); }
    }
}
