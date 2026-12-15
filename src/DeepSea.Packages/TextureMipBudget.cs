namespace DeepSea.Packages;

public readonly record struct TextureMipTail(int Width,int Height,int Offset);

public static class TextureMipBudget
{
    // Only validated complete power-of-two DXT mip chains; preserve block compression and channels.
    public static bool TryGetTail(DecodedTexture texture,int maxDimension,out TextureMipTail tail)
    {
        tail=default;
        int w=texture.Width,h=texture.Height;
        if (!texture.HasFullMipChain || !TextureReader.IsDxt(texture.Format) || maxDimension<4 ||
            w<1||h<1||w>16384||h>16384||(w&(w-1))!=0||(h&(h-1))!=0||
            Math.Max(w,h)<=maxDimension) return false;
        int full=TextureReader.CalculateFullMipChainSize(texture.Format,w,h);
        if(full<=0||texture.Data.Length!=full) return false;
        int offset=0;
        while(Math.Max(w,h)>maxDimension)
        {
            offset+=TextureReader.CalculateMipByteSize(texture.Format,w,h);
            w=Math.Max(1,w/2); h=Math.Max(1,h/2);
        }
        if(offset<=0||offset>=full||full-offset!=TextureReader.CalculateFullMipChainSize(texture.Format,w,h)) return false;
        tail=new(w,h,offset);
        return true;
    }
}
