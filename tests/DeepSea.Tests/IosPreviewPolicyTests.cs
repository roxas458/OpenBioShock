using DeepSea.Core;
namespace DeepSea.Tests;

internal static class IosPreviewPolicyTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        check("obs_ios_default_scale",IosPreviewPolicy.DefaultScale("iOS")=="adaptive",null);
        check("obs_ios_default_desktop",IosPreviewPolicy.DefaultScale("Windows")=="auto",null);
        check("obs_ios_cap_default",IosPreviewPolicy.FrameCap("iOS",0,false)==30,null);
        check("obs_ios_cap_override",IosPreviewPolicy.FrameCap("iOS",60,false)==60,null);
        check("obs_ios_capture_cap",IosPreviewPolicy.FrameCap("iOS",0,true)==0,null);
        check("obs_ios_mobile_gi_guard",!IosPreviewPolicy.AllowSdfgi(true,RenderBudget.ForBackend("quality","mobile")),null);
        check("obs_ios_desktop_gi",IosPreviewPolicy.AllowSdfgi(true,RenderBudget.FromName("quality")),null);
        check("obs_ios_no_unrequested_gi",!IosPreviewPolicy.AllowSdfgi(false,RenderBudget.FromName("quality")),null);
        check("obs_ios_warmup_guard",!IosPreviewPolicy.AllowWarmup(true,"iOS")&&IosPreviewPolicy.AllowWarmup(true,"Windows"),null);
    }
}
