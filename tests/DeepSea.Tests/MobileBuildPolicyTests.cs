using DeepSea.Core;
using DeepSea.Packages;

namespace DeepSea.Tests;

internal static class MobileBuildPolicyTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        check("obs_build_lua_mobile",!MobileBuildPolicy.AllowLua(true,true),null);
        check("obs_build_lua_desktop",MobileBuildPolicy.AllowLua(true,false)&&!MobileBuildPolicy.AllowLua(false,false),null);
        check("obs_build_map_mobile_default",MobileBuildPolicy.AllowAsyncMap(null,true,false),null);
        check("obs_build_map_mobile_disable",!MobileBuildPolicy.AllowAsyncMap("0",true,false),null);
        check("obs_build_map_capture",!MobileBuildPolicy.AllowAsyncMap("1",true,true),null);
        check("obs_build_map_desktop",!MobileBuildPolicy.AllowAsyncMap(null,false,false)&&MobileBuildPolicy.AllowAsyncMap("1",false,false),null);
        check("obs_build_block_mips",MobileBuildPolicy.RgbaBlockMipBytes(4,4)==48,null);
        check("obs_build_block_rect",MobileBuildPolicy.RgbaBlockMipBytes(8,4)==80,null);
        check("obs_build_block_invalid",MobileBuildPolicy.RgbaBlockMipBytes(0,4)==0&&MobileBuildPolicy.RgbaBlockMipBytes(512,4)==0,null);
        check("obs_build_disk",MobileBuildPolicy.CanFitImport(1024L*1024*1024,100,100),null);
        check("obs_build_disk_overflow",!MobileBuildPolicy.CanFitImport(long.MaxValue,long.MaxValue,1),null);
        using var cts=new CancellationTokenSource();
        cts.Cancel();
        bool canceled=false;
        try { MobileArchiveImport.Import("missing.zip","unused",cts.Token); }
        catch(OperationCanceledException) { canceled=true; }
        check("obs_build_cancel_before_io",canceled,null);
    }
}
