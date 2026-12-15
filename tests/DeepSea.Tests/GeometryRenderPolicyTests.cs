using DeepSea.Core;
using System.Numerics;
namespace DeepSea.Tests;

internal static class GeometryRenderPolicyTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        check("obs_geometry_cell_origin", GeometryRenderPolicy.TryInstanceCell(Vector3.Zero,1,out var origin) && origin==(0,0,0),null);
        check("obs_geometry_cell_negative", GeometryRenderPolicy.TryInstanceCell(new(-0.1f,8,15),1,out var cell) && cell==(-1,1,1),null);
        check("obs_geometry_reject_mirror", !GeometryRenderPolicy.TryInstanceCell(Vector3.Zero,-1,out _),null);
        check("obs_geometry_reject_singular", !GeometryRenderPolicy.TryInstanceCell(Vector3.Zero,0,out _),null);
        check("obs_geometry_reject_nan", !GeometryRenderPolicy.TryInstanceCell(new(float.NaN,0,0),1,out _),null);
        check("obs_geometry_lod_near", GeometryRenderPolicy.LodBand(29,1)==0,null);
        check("obs_geometry_lod_medium", GeometryRenderPolicy.LodBand(30,1)==1,null);
        check("obs_geometry_lod_far", GeometryRenderPolicy.LodBand(120,2)==2,null);
        check("obs_geometry_lod_invalid", GeometryRenderPolicy.LodBand(100,0)==0,null);
        check("obs_geometry_mobile_profile", GeometryRenderPolicy.MobileProfile(" Mobile-Preview ") && !GeometryRenderPolicy.MobileProfile("very-low"),null);
        check("obs_geometry_mobile_light", GeometryRenderPolicy.LocalLightFadeBegin(true,22)==18 && GeometryRenderPolicy.LocalLightFadeLength(true,8)==6,null);
        check("obs_geometry_desktop_light", GeometryRenderPolicy.LocalLightFadeBegin(false,22)==22,null);
        check("obs_geometry_shadow_protection", GeometryRenderPolicy.LocalShadowFade(true,false,false)==12 && GeometryRenderPolicy.LocalShadowFade(true,true,false)==18 && GeometryRenderPolicy.LocalShadowFade(true,false,true)==18,null);
        check("obs_geometry_pose_rate", GeometryRenderPolicy.PoseRate(true,28)==10 && GeometryRenderPolicy.PoseRate(true,27)==15 && GeometryRenderPolicy.PoseRate(false,30)==15,null);
        var clock = new PoseUpdateClock();
        check("obs_geometry_pose_first", clock.ShouldSample(0,true,10),null);
        check("obs_geometry_pose_paced", !clock.ShouldSample(0.06f,true,10) && clock.ShouldSample(0.05f,true,10),null);
        check("obs_geometry_pose_restore", clock.ShouldSample(0,false,10),null);
    }
}
