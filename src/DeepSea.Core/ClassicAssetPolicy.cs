namespace DeepSea.Core;

/// <summary>Resolve explicit, local-only UI bindings with a conservative file budget.</summary>
public static class ClassicAssetPolicy
{
    public static string? Resolve(string root,string relative,string extension,long maxBytes)
    {
        if(string.IsNullOrWhiteSpace(relative) || relative.Length>240 || relative.Contains('\\') ||
            relative.Contains(':') || relative.Any(char.IsControl) ||
            relative.Split('/').Any(s=>s.Length==0 || s=="." || s=="..") ||
            !string.Equals(Path.GetExtension(relative),extension,StringComparison.OrdinalIgnoreCase) || maxBytes<=0) return null;
        try
        {
            string path=Path.GetFullPath(Path.Combine(root,relative));
            // Reject reparse points, including symlinks, in the explicitly selected asset tree.
            string current=Path.GetFullPath(root);
            if(!Directory.Exists(current) || (File.GetAttributes(current)&FileAttributes.ReparsePoint)!=0) return null;
            foreach(string part in relative.Split('/'))
            {
                current=Path.Combine(current,part);
                if((File.GetAttributes(current)&FileAttributes.ReparsePoint)!=0) return null;
            }
            var info=new FileInfo(path);
            return info.Exists && info.Length>0 && info.Length<=maxBytes ? path:null;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {return null;}
    }
}
