using DeepSea.Core;
namespace DeepSea.Tests;

internal static class MobilePreviewPolicyTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        check("obs_mobile_log_limit",MobilePreviewPolicy.MaxLogBytes==262144,null);
        check("obs_mobile_log_rotate",MobilePreviewPolicy.RotateLog(262144)&&!MobilePreviewPolicy.RotateLog(262143),null);
        check("obs_mobile_log_control",MobilePreviewPolicy.CleanLogValue("a\nb\tc")=="a_b_c",null);
        check("obs_mobile_log_length",MobilePreviewPolicy.CleanLogValue(new string('x',300)).Length==120,null);
        check("obs_mobile_log_null",MobilePreviewPolicy.CleanLogValue(null)=="",null);
        check("obs_mobile_log_stage",MobilePreviewPolicy.CleanLogValue("initial_map_loaded")=="initial_map_loaded",null);
    }
}
