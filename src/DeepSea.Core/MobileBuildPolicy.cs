namespace DeepSea.Core;

public static class MobileBuildPolicy
{
    public static bool AllowLua(bool requested,bool mobile) => requested && !mobile;
    public static bool AllowAsyncMap(string? setting,bool mobile,bool capture) =>
        !capture && (setting == "1" || (mobile && setting != "0"));
    public static bool CanFitImport(long freeBytes,long archiveBytes,long expandedBytes)
    {
        const long reserve=256L*1024*1024;
        return freeBytes>=reserve && archiveBytes>=0 && expandedBytes>=0 &&
            archiveBytes<=freeBytes-reserve && expandedBytes<=freeBytes-reserve-archiveBytes;
    }
    public static long RgbaBlockMipBytes(int width,int height)
    {
        if(width<1 || height<1 || width>256 || height>256) return 0;
        long total=0;
        while(true)
        {
            total+=(long)((width+3)/4)*((height+3)/4)*16;
            if(width==1 && height==1) return total;
            width=Math.Max(1,width/2);height=Math.Max(1,height/2);
        }
    }
}
