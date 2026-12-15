using DeepSea.Core;
using System.Numerics;
namespace DeepSea.Tests;

internal static class VisibilityResidencyTests
{
    internal static void Run(Action<string, bool, string?> check)
    {
        var a = Vector3.Zero; var b = Vector3.UnitX; var c = Vector3.UnitY;
        check("obs_visibility_valid", VisibilityResidencyPolicy.ValidTriangle(a,b,c), null);
        check("obs_visibility_degenerate", !VisibilityResidencyPolicy.ValidTriangle(a,b,2*b), null);
        check("obs_visibility_nan", !VisibilityResidencyPolicy.ValidTriangle(a,b,new Vector3(float.NaN,0,0)), null);
        check("obs_visibility_tiny", !VisibilityResidencyPolicy.ValidTriangle(a,b*0.001f,c*0.001f), null);
        check("obs_visibility_bounds", !VisibilityResidencyPolicy.ValidTriangle(a,b,new Vector3(100001,0,0)), null);
        check("obs_visibility_cell", VisibilityResidencyPolicy.BspCellSize(true)==8 && VisibilityResidencyPolicy.BspCellSize(false)==12, null);
        long limit = 512L*1024*1024;
        check("obs_residency_quality", VisibilityResidencyPolicy.MipLimit(false,true,limit,limit)==0, null);
        check("obs_residency_default", VisibilityResidencyPolicy.MipLimit(true,false,limit,limit)==512, null);
        check("obs_residency_high", VisibilityResidencyPolicy.MipLimit(true,true,limit,limit)==256, null);
        check("obs_residency_low", VisibilityResidencyPolicy.MipLimit(true,true,limit/2,limit)==512, null);
        check("obs_residency_unknown", VisibilityResidencyPolicy.MipLimit(true,true,double.NaN,limit)==512, null);
        var t = new SpeculativeTextureResidency();
        t.Mark(1); t.Mark(2); t.Mark(2); t.Claim(1);
        check("obs_residency_only_unclaimed", t.Drain().SequenceEqual(new[]{2}), null);
        check("obs_residency_drain_once", t.Drain().Length==0, null);
        t.Mark(3); t.Claim(3);
        check("obs_residency_claim", t.Drain().Length==0, null);
    }
}
