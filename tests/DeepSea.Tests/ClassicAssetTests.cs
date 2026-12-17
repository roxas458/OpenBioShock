using DeepSea.Core;
namespace DeepSea.Tests;

internal static class ClassicAssetTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        string root=Directory.CreateTempSubdirectory("obs-ui-").FullName;
        try
        {
            string path=Path.Combine(root,"icon.png");
            File.WriteAllBytes(path,new byte[8]);
            check("obs_ui_asset_local",ClassicAssetPolicy.Resolve(root,"icon.png",".png",8)==path,null);
            check("obs_ui_asset_size",ClassicAssetPolicy.Resolve(root,"icon.png",".png",7) is null,null);
            check("obs_ui_asset_parent",ClassicAssetPolicy.Resolve(root,"../icon.png",".png",100) is null,null);
            check("obs_ui_asset_absolute",ClassicAssetPolicy.Resolve(root,"/icon.png",".png",100) is null,null);
            check("obs_ui_asset_wrong_extension",ClassicAssetPolicy.Resolve(root,"icon.png",".ttf",100) is null,null);
            check("obs_ui_asset_missing",ClassicAssetPolicy.Resolve(root,"missing.png",".png",100) is null,null);
            check("obs_ui_asset_windows_path",ClassicAssetPolicy.Resolve(root,"C:\\icon.png",".png",100) is null,null);
            check("obs_ui_asset_empty_segment",ClassicAssetPolicy.Resolve(root,"a//icon.png",".png",100) is null,null);
        }
        finally{Directory.Delete(root,true);}
    }
}
