using DeepSea.Core;
using DeepSea.Packages;
using Godot;
using System.Security.Cryptography;

namespace DeepSea.Game;

/// <summary>Optional local offline-compressed cache. Never trust a sidecar without checking size and GPU support.</summary>
internal static class MobileCompressedTexture
{
    internal static ImageTexture? TryLoad(DecodedTexture source,Image rgba)
    {
        if (!MobileCompatibilityPolicy.RuntimeCompressionCandidate(true,source.Format==PackagePixelFormat.Dxt5n,
            System.Environment.GetEnvironmentVariable("OPENBIOSHOCK_MOBILE_COMPRESSED_CACHE")=="1",true)) return null;
        bool astc=IosPreviewPolicy.IsIos(OS.GetName());
        if (rgba.GetFormat()!=Image.Format.Rgba8 || !rgba.HasMipmaps()) return null;
        var rd=RenderingServer.GetRenderingDevice();
        if (rd is null) return null;
        // Godot RenderingDevice DataFormat: ETC2 RGBA8 UNORM/SRGB=150/151, ASTC 4x4 UNORM/SRGB=156/157.
        // Require sampling in both interpretations; ImageTexture may be used for color and masks.
        int format=astc?156:150;
        if (!rd.TextureIsFormatSupportedForUsage((RenderingDevice.DataFormat)format,RenderingDevice.TextureUsageBits.SamplingBit) ||
            !rd.TextureIsFormatSupportedForUsage((RenderingDevice.DataFormat)(format+1),RenderingDevice.TextureUsageBits.SamplingBit)) return null;
        int w=rgba.GetWidth(),h=rgba.GetHeight();
        long bytes=MobileBuildPolicy.RgbaBlockMipBytes(w,h);
        if(bytes<=0) return null;
        string digest=Convert.ToHexString(SHA256.HashData(rgba.GetData())).ToLowerInvariant();
        string name=$"{digest}-{w}x{h}."+ (astc?"astc4x4":"etc2rgba");
        string path=ProjectSettings.GlobalizePath("user://texture-cache/"+name);
        try
        {
            if(!File.Exists(path) || new FileInfo(path).Length!=bytes) return null;
            byte[] payload=File.ReadAllBytes(path);
            if(payload.LongLength!=bytes) return null;
            // Godot Image.Format values are named in the managed bindings.
            // FORMAT_ASTC_4x4=35; FORMAT_ETC2_RGBA8=31 (Godot 4.7 Image.Format).
            using var compressed=Image.CreateFromData(w,h,true,(Image.Format)(astc?35:31),payload);
            if(compressed is null || compressed.IsEmpty() || !compressed.IsCompressed()) return null;
            return ImageTexture.CreateFromImage(compressed);
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return null; }
    }
}
