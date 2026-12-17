using DeepSea.Packages;
using System.Text.Json;

namespace DeepSea.Inspector;

/// <summary>Report schema and filenames only, not retail text or asset bytes.</summary>
internal static class ClassicUiAudit
{
    internal static int Run(string root)
    {
        try
        {
            string content=Path.Combine(root,"Content");
            var cfg=new ConfigIniArchive(Path.Combine(content,"ConfigINI.IBF"));
            var files=cfg.FileNames.Where(n=>n.Equals("Gui.ini",StringComparison.OrdinalIgnoreCase)||
                n.Equals("Difficulty.ini",StringComparison.OrdinalIgnoreCase)).ToArray();
            var schema=files.Select(file=>new
            {
                File=file,
                Sections=cfg.GetSectionNames(file).Select(section=>new
                {
                    Name=section,
                    Keys=cfg.GetSection(file,section)?.Keys.OrderBy(x=>x,StringComparer.OrdinalIgnoreCase).ToArray()??Array.Empty<string>(),
                    HasBackgroundMovie=cfg.TryGetGuiMovieConfig(section) is not null
                }).ToArray()
            }).ToArray();
            var locales=Directory.EnumerateFiles(content,"*").Where(path=>
                Path.GetFileName(path).StartsWith("Localized",StringComparison.OrdinalIgnoreCase)&&
                Path.GetExtension(path).Equals(".lbf",StringComparison.OrdinalIgnoreCase))
                .Select(path=>new {File=Path.GetFileName(path),Bytes=new FileInfo(path).Length}).ToArray();
            string movies=Path.Combine(content,"BinkMovies");
            var movieNames=Directory.Exists(movies)?Directory.EnumerateFiles(movies,"*")
                .Where(path=>Path.GetExtension(path).Equals(".bik",StringComparison.OrdinalIgnoreCase))
                .Select(path=>Path.GetFileName(path)).ToArray():Array.Empty<string?>();
            Console.WriteLine(JsonSerializer.Serialize(new{Schema=schema,Locales=locales,MovieFiles=movieNames,
                Note="Discovery only. Does not certify visual parity or export retail media."},new JsonSerializerOptions{WriteIndented=true}));
            return files.Length>0?0:1;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {Console.Error.WriteLine("UI audit failed: "+ex.GetType().Name);return 1;}
    }
}
