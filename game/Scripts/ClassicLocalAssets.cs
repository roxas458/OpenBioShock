using DeepSea.Core;
using DeepSea.Packages;
using Godot;

namespace DeepSea.Game;

/// <summary>Optional local-only bindings for verified extracts and exact archive strings.</summary>
internal static class ClassicLocalAssets
{
    private static readonly Dictionary<string,string> Labels=new(StringComparer.Ordinal);
    private static readonly Dictionary<string,Texture2D> Icons=new(StringComparer.Ordinal);
    private static FontFile? _font;
    internal static FontFile? Font=>_font;
    internal static Texture2D? Background {get;private set;}
    internal static string? Movie {get;private set;}
    internal static string Text(string key,string fallback)=>Labels.GetValueOrDefault(key,fallback);
    internal static Texture2D? Icon(string key)=>Icons.GetValueOrDefault(key);

    internal static void Load(string originalRoot)
    {
        // Existing controls keep their own references until the scene is released.
        Labels.Clear(); Icons.Clear(); _font=null; Background=null; Movie=null;
        string root=ProjectSettings.GlobalizePath("user://classic-ui");
        string? configPath=ClassicAssetPolicy.Resolve(root,"bindings.cfg",".cfg",64*1024);
        if(configPath is null) return;
        using var cfg=new ConfigFile();
        if(cfg.Load(configPath)!=Error.Ok) return;
        try
        {
            string Value(string group,string key)=>cfg.GetValue(group,key,"").AsString();
            string? Asset(string key,string extension,long max)=>ClassicAssetPolicy.Resolve(root,Value("assets",key),extension,max);
            string? font=Asset("font",".ttf",8*1024*1024)??Asset("font",".otf",8*1024*1024);
            if(font is not null)
            {
                var loaded=new FontFile();
                if(loaded.LoadDynamicFont(font)==Error.Ok)_font=loaded;
                else loaded.Dispose();
            }
            Background=LoadImage(Asset("background",".png",16*1024*1024));
            Movie=Asset("movie",".ogv",256L*1024*1024);
            foreach(string key in new[]{"Continue","NewGame","LoadGame","Options","Credits","Exit","Resume","Save","Load","MainMenu","QuitToDesktop","Back"})
            {
                var icon=LoadImage(Asset("icon_"+key,".png",2*1024*1024),512);
                if(icon is not null)Icons[key]=icon;
            }
            string archiveName=Value("locale","archive");
            // Only a named Localized*.lbf in the installed Content folder is accepted.
            if(archiveName.StartsWith("Localized",StringComparison.OrdinalIgnoreCase) &&
                !archiveName.Contains('/') && archiveName.EndsWith(".lbf",StringComparison.OrdinalIgnoreCase) &&
                ClassicAssetPolicy.Resolve(Path.Combine(originalRoot,"Content"),archiveName,".lbf",64L*1024*1024) is string archivePath)
            {
                var archive=new ConfigIniArchive(archivePath);
                foreach(string key in new[]{"Continue","NewGame","LoadGame","Options","Credits","Exit","Resume","Save","Load","MainMenu","QuitToDesktop","Back","Easy","Medium","Hard"})
                {
                    var binding=Value("locale",key).Split('|');
                    if(binding.Length!=3)continue;
                    string? text=archive.GetString(binding[0],binding[1],binding[2]);
                    text=text?.Trim().Trim('"');
                    if(!string.IsNullOrWhiteSpace(text) && text.Length<=100 && !text.Any(char.IsControl))Labels[key]=text;
                }
            }
        }
        catch(Exception ex) when(ex is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException or NotSupportedException)
        {GD.PushWarning("Optional classic UI bindings unavailable: "+ex.GetType().Name);}
    }
    private static Texture2D? LoadImage(string? path,int maxDimension=4096)
    {
        if(path is null)return null;
        // Check PNG header dimensions before decoding to bound the expanded image.
        using(var file=File.OpenRead(path))
        {
            Span<byte> header=stackalloc byte[24];
            if(file.Read(header)!=24 || !header[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}) ||
                !header[12..16].SequenceEqual("IHDR"u8))return null;
            uint w=System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(header[16..20]);
            uint h=System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(header[20..24]);
            if(w==0||h==0||w>maxDimension||h>maxDimension)return null;
        }
        using var image=new Image();
        if(image.Load(path)!=Error.Ok || image.IsEmpty())return null;
        return ImageTexture.CreateFromImage(image);
    }
}
