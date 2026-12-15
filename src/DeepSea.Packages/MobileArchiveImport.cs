using System.IO.Compression;

namespace DeepSea.Packages;

/// <summary>Import into a fresh private staging directory. Never overwrite an existing game root.</summary>
public static class MobileArchiveImport
{
    public const long MaxArchiveBytes=24L*1024*1024*1024;
    public const long MaxExpandedBytes=32L*1024*1024*1024;
    public const int MaxEntries=50000;
    public static string? ContentRelativePath(string path)
    {
        if (string.IsNullOrEmpty(path) || path.Length>512 || path.Contains('\\') || path.Contains(':') ||
            path.StartsWith('/') || path.Any(char.IsControl)) return null;
        string[] parts=path.TrimEnd('/').Split('/');
        if (parts.Any(p=>p.Length==0 || p is "." or ".." || p.EndsWith('.') || p.EndsWith(' '))) return null;
        int content=Array.FindIndex(parts,p=>p=="Content");
        if (content<0 || content>1 || content==parts.Length-1) return null;
        return string.Join('/',parts.Skip(content));
    }

    public static string Import(string archivePath,string destination,CancellationToken cancellationToken=default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (new FileInfo(archivePath).Length>MaxArchiveBytes) throw new InvalidDataException("Archive exceeds size limit.");
        if (Directory.Exists(destination) || File.Exists(destination)) throw new IOException("Import destination already exists.");
        Directory.CreateDirectory(destination);
        try
        {
            using var zip=ZipFile.OpenRead(archivePath);
            if (zip.Entries.Count>MaxEntries) throw new InvalidDataException("Too many archive entries.");
            long total=0, expected=0;
            foreach(var entry in zip.Entries)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if(entry.FullName.EndsWith('/') || ContentRelativePath(entry.FullName) is null) continue;
                if(entry.Length<0 || entry.Length>MaxExpandedBytes-expected) throw new InvalidDataException("Expanded archive exceeds size limit.");
                expected+=entry.Length;
            }
            var drive=new DriveInfo(Path.GetPathRoot(Path.GetFullPath(destination))!);
            if(drive.IsReady && drive.AvailableFreeSpace<expected+256L*1024*1024) throw new IOException("Not enough free space for extracted game data.");
            byte[] buffer=new byte[128*1024];
            var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in zip.Entries)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (entry.FullName.EndsWith('/')) continue;
                string? relative=ContentRelativePath(entry.FullName);
                if (relative is null) continue;
                // Do not extract Unix symlinks or special files, and never follow existing links.
                int type=(entry.ExternalAttributes>>16)&0xf000;
                if (type!=0 && type!=0x8000) throw new InvalidDataException("Archive contains a nonregular file.");
                if (!seen.Add(relative)) throw new InvalidDataException("Duplicate archive file.");
                if (entry.Length<0 || entry.Length>MaxExpandedBytes-total) throw new InvalidDataException("Expanded archive exceeds size limit.");
                string target=Path.Combine(destination,relative.Replace('/',Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var input=entry.Open();
                using var output=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None);
                long written=0;
                for(int n;(n=input.Read(buffer,0,buffer.Length))>0;)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (n>entry.Length-written || n>MaxExpandedBytes-total) throw new InvalidDataException("Unexpected archive expansion.");
                    output.Write(buffer,0,n); written+=n; total+=n;
                }
                if (written!=entry.Length) throw new InvalidDataException("Incomplete archive entry.");
            }
            cancellationToken.ThrowIfCancellationRequested();
            if (InstallPreflight.CheckOriginal(destination) is string issue) throw new InvalidDataException(issue);
            return destination;
        }
        catch
        {
            try { Directory.Delete(destination,true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            throw;
        }
    }
}
