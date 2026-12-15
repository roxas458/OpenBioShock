using DeepSea.Core;
namespace DeepSea.Tests;

internal static class MobileRenderingPolicyTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        check("obs_mobile_platform_android", MobileRenderingPolicy.MobilePlatform("Android"),null);
        check("obs_mobile_platform_ios", MobileRenderingPolicy.MobilePlatform("iOS"),null);
        check("obs_mobile_platform_desktop", !MobileRenderingPolicy.MobilePlatform("Windows"),null);
        check("obs_mobile_backend", MobileRenderingPolicy.LimitedBackend("mobile") && MobileRenderingPolicy.LimitedBackend("gl_compatibility") && !MobileRenderingPolicy.LimitedBackend("forward_plus"),null);
        check("obs_mobile_backend_budget", RenderBudget.ForBackend("quality","mobile") is { ShadowedLights:4, AmbientOcclusion:false, ScreenIndirect:false, Reflections:false, GlobalIllumination:false, VolumetricFog:false },null);
        check("obs_mobile_desktop_unchanged", RenderBudget.ForBackend("performance","forward_plus")==RenderBudget.FromName("performance") && RenderBudget.FromName("performance").VolumetricFog,null);
        check("obs_mobile_portable", MobileRenderingPolicy.PortableTextures("Android",false) && MobileRenderingPolicy.PortableTextures("Windows",true) && !MobileRenderingPolicy.PortableTextures("Windows",false),null);
        check("obs_mobile_mip_limit", MobileRenderingPolicy.TextureLimit(0,true)==256 && MobileRenderingPolicy.TextureLimit(512,true)==256 && MobileRenderingPolicy.TextureLimit(128,true)==128 && MobileRenderingPolicy.TextureLimit(512,false)==512,null);
        check("obs_mobile_fps_cap", MobileRenderingPolicy.EffectiveFrameLimit(0,true,false)==30,null);
        check("obs_mobile_fps_override", MobileRenderingPolicy.EffectiveFrameLimit(60,true,false)==60,null);
        check("obs_mobile_fps_capture", MobileRenderingPolicy.EffectiveFrameLimit(0,true,true)==0 && MobileRenderingPolicy.EffectiveFrameLimit(0,false,false)==0,null);
        check("obs_mobile_fit_rect", MobileRenderingPolicy.FitDimensions(1024,512,256)==(256,128),null);
        check("obs_mobile_fit_thin", MobileRenderingPolicy.FitDimensions(1,1024,256)==(1,256),null);
        check("obs_mobile_fit_no_upscale", MobileRenderingPolicy.FitDimensions(64,32,256)==(64,32),null);
        check("obs_mobile_mip_bytes", MobileRenderingPolicy.EstimatedRgbaMipBytes(4,4)==84 && MobileRenderingPolicy.EstimatedRgbaMipBytes(0,4)==0,null);
        check("obs_mobile_mip_bytes_rect", MobileRenderingPolicy.EstimatedRgbaMipBytes(4,2)==44,null);
    }
}
