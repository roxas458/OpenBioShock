using System.Numerics;

namespace DeepSea.Core;

public readonly record struct MobileSafeRect(Vector2 Origin, Vector2 Size)
{
    public static MobileSafeRect Full => new(Vector2.Zero,Vector2.One);
    public static MobileSafeRect FromPixels(int screenWidth,int screenHeight,int x,int y,int width,int height)
    {
        if (screenWidth<=0 || screenHeight<=0 || width<=0 || height<=0 ||
            x<0 || y<0 || (long)x+width>screenWidth || (long)y+height>screenHeight ||
            width<screenWidth*0.5 || height<screenHeight*0.5) return Full;
        return new(new(x/(float)screenWidth,y/(float)screenHeight),
            new(width/(float)screenWidth,height/(float)screenHeight));
    }
    public Vector2 Normalize(Vector2 position) => (position-Origin)/Size;
}
public static class MobileCompatibilityPolicy
{
    public static bool ExternalMovieDecoderAllowed(string? platform) => !MobileRenderingPolicy.MobilePlatform(platform);
    public static bool RuntimeCompressionCandidate(bool portable,bool packedNormal,bool enabled,bool gpuSupported) =>
        portable && !packedNormal && enabled && gpuSupported;
}
