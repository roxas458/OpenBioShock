namespace DeepSea.Core;

/// <summary>Conservative renderer and resource policies; not a device capability probe.</summary>
public static class MobileRenderingPolicy
{
    public static bool MobilePlatform(string? platform) =>
        string.Equals(platform, "Android", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(platform, "iOS", StringComparison.OrdinalIgnoreCase);

    public static bool LimitedBackend(string? renderer) =>
        renderer is "mobile" or "gl_compatibility";

    public static bool PortableTextures(string? platform, bool force) => force || MobilePlatform(platform);

    public static int TextureLimit(int profileLimit, bool portable) =>
        portable ? (profileLimit > 0 ? Math.Min(profileLimit, 256) : 256) : profileLimit;

    public static int EffectiveFrameLimit(int configured, bool mobile, bool deterministic) =>
        mobile && !deterministic && configured == 0 ? 30 : configured;

    public static (int Width, int Height) FitDimensions(int width, int height, int cap)
    {
        if (width <= 0 || height <= 0 || cap <= 0 || Math.Max(width,height) <= cap) return (width,height);
        double scale = (double)cap / Math.Max(width,height);
        return (Math.Max(1,(int)Math.Floor(width*scale)), Math.Max(1,(int)Math.Floor(height*scale)));
    }

    public static long EstimatedRgbaMipBytes(int width, int height)
    {
        if (width <= 0 || height <= 0 || width > 16384 || height > 16384) return 0;
        long bytes=0;
        while (true)
        {
            bytes += (long)width*height*4;
            if (width==1 && height==1) return bytes;
            width=Math.Max(1,width/2); height=Math.Max(1,height/2);
        }
    }
}
