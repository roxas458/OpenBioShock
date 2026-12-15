using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;

namespace DeepSea.Packages;

public static class ModAssetRules
{
    public const int MaxGlbBytes = 8 * 1024 * 1024;
    public const int MaxWavBytes = 2 * 1024 * 1024;
    public static bool ValidPlacement(float x,float y,float z,float scale) =>
        float.IsFinite(x) && float.IsFinite(y) && float.IsFinite(z) && Math.Abs(x)<=10000 && Math.Abs(y)<=10000 && Math.Abs(z)<=10000 && scale is >=0.01f and <=10f;

    public static string Signature(IEnumerable<(string Id,string Version)> mods, bool scripts)
    {
        var entries = mods.Select(m => new[] {m.Id,m.Version}).ToArray();
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { entries, scripts = entries.Length > 0 && scripts })));
    }

    private static uint U32(ReadOnlySpan<byte> bytes,int offset) => BinaryPrimitives.ReadUInt32LittleEndian(bytes[offset..]);
    private static ushort U16(ReadOnlySpan<byte> bytes,int offset) => BinaryPrimitives.ReadUInt16LittleEndian(bytes[offset..]);

    // Narrow, self-contained static GLB subset; no external resources or extension hooks.
    public static bool ValidGlb(ReadOnlySpan<byte> data)
    {
        if (data.Length < 28 || data.Length > MaxGlbBytes || U32(data,0)!=0x46546C67 || U32(data,4)!=2 || U32(data,8)!=data.Length) return false;
        uint jsonLength=U32(data,12);
        if (jsonLength==0 || jsonLength>256*1024 || jsonLength%4!=0 || jsonLength>data.Length-28 || U32(data,16)!=0x4E4F534A) return false;
        int bin=20+(int)jsonLength;
        if (U32(data,bin+4)!=0x004E4942 || U32(data,bin)!=data.Length-bin-8) return false;
        try
        {
            using var doc=JsonDocument.Parse(data.Slice(20,(int)jsonLength).ToArray());
            var root=doc.RootElement;
            if (root.GetProperty("asset").GetProperty("version").GetString()!="2.0" || !SafeJson(root)) return false;
            if (!root.TryGetProperty("buffers",out var buffers) || buffers.GetArrayLength()!=1 || buffers[0].GetProperty("byteLength").GetInt64()>data.Length-bin-8) return false;
            foreach (var key in new[]{"nodes","meshes","materials","bufferViews","accessors","scenes"})
                if (root.TryGetProperty(key,out var arr) && arr.GetArrayLength()>128) return false;
            if (!root.TryGetProperty("meshes",out var meshes) || meshes.GetArrayLength()==0) return false;
            if (root.TryGetProperty("accessors",out var acc))
                foreach(var a in acc.EnumerateArray()) if(a.GetProperty("count").GetInt64() is <1 or >100000) return false;
            // Do not allow arbitrary node graphs in the initial importer.
            if (!root.TryGetProperty("nodes",out var nodes) || nodes.GetArrayLength()!=1 || nodes[0].TryGetProperty("children",out _)) return false;
            // Initial subset allows numeric PBR materials, not embedded compressed images.
            if (root.TryGetProperty("images",out _) || root.TryGetProperty("textures",out _)) return false;
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException) { return false; }
    }

    private static bool SafeJson(JsonElement element)
    {
        if(element.ValueKind==JsonValueKind.Object)
        {
            foreach(var p in element.EnumerateObject())
                if (p.Name is "uri" or "extensions" or "extensionsUsed" or "extensionsRequired" or "skins" or "animations" or "cameras" or "sparse" or "extras" or "targets" || !SafeJson(p.Value)) return false;
        }
        else if(element.ValueKind==JsonValueKind.Array)
            foreach(var item in element.EnumerateArray()) if(!SafeJson(item)) return false;
        return true;
    }

    // Standard little-endian PCM WAV, mono/stereo, 16-bit. No compressed audio.
    public static bool ValidWav(ReadOnlySpan<byte> data)
    {
        if(data.Length<44 || data.Length>MaxWavBytes || !data[..4].SequenceEqual("RIFF"u8) || U32(data,4)!=data.Length-8 || !data[8..12].SequenceEqual("WAVE"u8)) return false;
        int p=12, channels=0, rate=0, payload=0;
        bool fmt=false, found=false;
        while(p<=data.Length-8)
        {
            var name=data.Slice(p,4); uint size=U32(data,p+4); p+=8;
            if(size>data.Length-p) return false;
            if(name.SequenceEqual("fmt "u8))
            {
                if(fmt || size!=16 || U16(data,p)!=1 || U16(data,p+14)!=16) return false;
                channels=U16(data,p+2); uint hz=U32(data,p+4);
                if(channels is <1 or >2 || hz is <8000 or >48000 || U16(data,p+12)!=channels*2 || U32(data,p+8)!=hz*channels*2) return false;
                rate=(int)hz; fmt=true;
            }
            else if(name.SequenceEqual("data"u8))
            {
                if(found || !fmt) return false;
                payload=(int)size; found=true;
            }
            else return false;
            p+=(int)size+(int)(size&1);
        }
        return p==data.Length && fmt && found && payload>0 && payload%(channels*2)==0 && payload<=rate*channels*2*10;
    }
}
