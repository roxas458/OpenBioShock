using DeepSea.Core;
using DeepSea.Packages;

namespace DeepSea.Tests;

internal static class RuntimeStabilityTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        var clock=new SpatialProbeClock();
        check("openbs_probe_initial",clock.ShouldProbe(0),null);
        check("openbs_probe_throttle",!clock.ShouldProbe(0.03f)&&!clock.ShouldProbe(0.03f),null);
        check("openbs_probe_resume",clock.ShouldProbe(0.04f),null);
        check("openbs_probe_invalid",!clock.ShouldProbe(float.NaN),null);
        clock.Reset();check("openbs_probe_reset",clock.ShouldProbe(0),null);
        foreach(var format in new[]{PackagePixelFormat.Dxt1,PackagePixelFormat.Dxt5n})
        {
            var bytes=new byte[TextureReader.CalculateFullMipChainSize(format,1024,512)];
            var d=new DecodedTexture(1,"Fixture",format,1024,512,bytes,true,default);
            check("openbs_mip_tail_"+format,TextureMipBudget.TryGetTail(d,512,out var tail)&&tail.Width==512&&tail.Height==256&&tail.Offset==TextureReader.CalculateMipByteSize(format,1024,512),null);
            check("openbs_mip_short_"+format,!TextureMipBudget.TryGetTail(d with {Data=new byte[8]},512,out _),null);
            check("openbs_mip_keep_"+format,!TextureMipBudget.TryGetTail(d,1024,out _),null);
        }
    }
}
