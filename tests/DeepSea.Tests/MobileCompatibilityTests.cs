using DeepSea.Core;
using DeepSea.Packages;
using System.Numerics;
namespace DeepSea.Tests;

internal static class MobileCompatibilityTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        var rect=MobileSafeRect.FromPixels(1000,500,40,20,920,460);
        check("obs_safe_origin",rect.Origin==new Vector2(.04f,.04f),null);
        check("obs_safe_size",rect.Size==new Vector2(.92f,.92f),null);
        check("obs_safe_normalize",Vector2.Distance(rect.Normalize(new(.5f,.5f)),new(.5f,.5f))<.0001f,null);
        check("obs_safe_invalid",MobileSafeRect.FromPixels(100,50,99,0,20,50)==MobileSafeRect.Full,null);
        check("obs_safe_zero",MobileSafeRect.FromPixels(0,0,0,0,0,0)==MobileSafeRect.Full,null);
        check("obs_import_root",MobileArchiveImport.ContentRelativePath("Content/Maps/a.bsm")=="Content/Maps/a.bsm",null);
        check("obs_import_wrapped",MobileArchiveImport.ContentRelativePath("BioShock/Content/Maps/a.bsm")=="Content/Maps/a.bsm",null);
        check("obs_import_parent",MobileArchiveImport.ContentRelativePath("Content/../a.bsm")==null,null);
        check("obs_import_backslash",MobileArchiveImport.ContentRelativePath("Content/Maps\\a.bsm")==null,null);
        check("obs_import_absolute",MobileArchiveImport.ContentRelativePath("/Content/Maps/a.bsm")==null,null);
        check("obs_import_drive",MobileArchiveImport.ContentRelativePath("C:/Content/Maps/a.bsm")==null,null);
        check("obs_import_no_executable_root",MobileArchiveImport.ContentRelativePath("Builds/launcher.exe")==null,null);
        check("obs_import_empty",MobileArchiveImport.ContentRelativePath("Content//a.bsm")==null,null);
        check("obs_mobile_movie_guard",!MobileCompatibilityPolicy.ExternalMovieDecoderAllowed("iOS") && !MobileCompatibilityPolicy.ExternalMovieDecoderAllowed("Android") && MobileCompatibilityPolicy.ExternalMovieDecoderAllowed("Windows"),null);
        check("obs_mobile_compression_gate",MobileCompatibilityPolicy.RuntimeCompressionCandidate(true,false,true,true),null);
        check("obs_mobile_compression_packed",!MobileCompatibilityPolicy.RuntimeCompressionCandidate(true,true,true,true),null);
        check("obs_mobile_compression_capability",!MobileCompatibilityPolicy.RuntimeCompressionCandidate(true,false,true,false),null);
    }
}
