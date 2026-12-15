using System.Numerics;

namespace DeepSea.Packages;

/// <summary>Render-only opaque architecture batching within bounded spatial cells.
/// Collision geometry and actor identities are untouched.</summary>
public static class BspRenderBatcher
{
    public const float DefaultCellSize = 12f;
    private const int MaxVertices = 16384;
    private const int MaxIndices = 49152;
    public static List<BspRenderSurface> Batch(IReadOnlyList<BspRenderSurface> source, IReadOnlyDictionary<int,ResolvedMaterial> materials, float cellSize = DefaultCellSize)
    {
        if (!float.IsFinite(cellSize) || cellSize < 4f || cellSize > 24f) cellSize = DefaultCellSize;
        var result = new List<BspRenderSurface>();
        var groups = new Dictionary<(int Material,uint Flags,int X,int Y,int Z), List<BspRenderSurface>>();
        foreach (var surface in source)
        {
            if (!materials.TryGetValue(surface.MaterialRef,out var mat) || !Eligible(mat) || !TryCell(surface,cellSize,out var cell))
            {
                result.Add(surface);
                continue;
            }
            var key = (surface.MaterialRef,surface.PolyFlags,cell.X,cell.Y,cell.Z);
            if(!groups.TryGetValue(key,out var group)) groups[key]=group=new();
            group.Add(surface);
        }
        foreach(var group in groups.Values)
        {
            var pending=new List<BspRenderSurface>();
            int vertices=0, indices=0;
            foreach(var surface in group)
            {
                if(vertices+surface.Vertices.Length>MaxVertices || indices+surface.Indices.Length>MaxIndices)
                {
                    Flush(pending,result);
                    vertices=indices=0;
                }
                pending.Add(surface);
                vertices+=surface.Vertices.Length;
                indices+=surface.Indices.Length;
            }
            Flush(pending,result);
        }
        return result;
    }

    public static bool Eligible(ResolvedMaterial m) =>
        m.ShaderKind==MaterialShaderKind.Standard && m.BlendMode==MaterialBlendMode.Opaque &&
        m.SequenceFrames is not {Count:>0} && m.SwitchMaterialRefs is not {Count:>0} &&
        m.DiffuseUvAnimator is null && m.EmissiveUvAnimator is null && m.EmissiveColorCycle is null &&
        !m.HasFacingColorEmission && !m.HasWindowColorEmission && m.BackFadeDistance<=0 && m.NearClipFadeDistance<=0;

    private static bool TryCell(BspRenderSurface s,float cellSize,out (int X,int Y,int Z) cell)
    {
        cell=default;
        if(s.Group!=BspGroupKind.Architecture || s.Vertices.Length==0 || s.Vertices.Length>MaxVertices ||
            s.Normals.Length!=s.Vertices.Length || s.Uvs.Length!=s.Vertices.Length ||
            s.Indices.Length==0 || s.Indices.Length>MaxIndices || s.Indices.Length%3!=0 ||
            s.Indices.Any(i=>i<0||i>=s.Vertices.Length)) return false;
        static bool Valid(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z)&&
            Math.Abs(p.X)<100000&&Math.Abs(p.Y)<100000&&Math.Abs(p.Z)<100000;
        (int,int,int) Cell(Vector3 p)=>((int)MathF.Floor(p.X/cellSize),(int)MathF.Floor(p.Y/cellSize),(int)MathF.Floor(p.Z/cellSize));
        if(!Valid(s.Vertices[0])) return false;
        cell=Cell(s.Vertices[0]);
        foreach(var p in s.Vertices) if(!Valid(p)||Cell(p)!=cell) return false;
        return true;
    }

    internal static BspRenderSurface Merge(IReadOnlyList<BspRenderSurface> surfaces)
    {
        var first=surfaces[0];
        var v=new Vector3[surfaces.Sum(s=>s.Vertices.Length)];
        var n=new Vector3[v.Length];
        var uv=new Vector2[v.Length];
        var ix=new int[surfaces.Sum(s=>s.Indices.Length)];
        int vo=0, io=0;
        foreach(var s in surfaces)
        {
            s.Vertices.CopyTo(v,vo);s.Normals.CopyTo(n,vo);s.Uvs.CopyTo(uv,vo);
            foreach(int i in s.Indices) ix[io++]=i+vo;
            vo+=s.Vertices.Length;
        }
        return first with {Vertices=v,Normals=n,Uvs=uv,Indices=ix};
    }

    private static void Flush(List<BspRenderSurface> pending,List<BspRenderSurface> result)
    {
        if(pending.Count==1) result.Add(pending[0]);
        else if(pending.Count>1) result.Add(Merge(pending));
        pending.Clear();
    }
}
