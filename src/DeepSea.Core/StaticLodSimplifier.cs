using System.Numerics;

namespace DeepSea.Core;

/// <summary>Bounded experimental index-only vertex clustering for decorative static surfaces.
/// Boundary vertices stay fixed; no mutation of the original vertices, indices or collision.</summary>
public static class StaticLodSimplifier
{
    public readonly record struct Result(int[] Indices, float Error);

    public static bool TrySimplify(Vector3[] positions, Vector3[] normals, Vector2[] uvs,
        int[] source, float relativeCell, out Result result)
    {
        result = default;
        if (positions.Length < 4 || positions.Length > 32768 || normals.Length != positions.Length ||
            uvs.Length != positions.Length || source.Length < 96 || source.Length > 98304 ||
            source.Length % 3 != 0 || !float.IsFinite(relativeCell) || relativeCell < 0.02f || relativeCell > 0.25f)
            return false;
        static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
        static (int,int) Edge(int a, int b) => a < b ? (a,b) : (b,a);
        var edges = new Dictionary<(int,int),int>();
        var used = new HashSet<int>();
        for (int i = 0; i < source.Length; i += 3)
        {
            int a=source[i], b=source[i+1], c=source[i+2];
            if ((uint)a >= (uint)positions.Length || (uint)b >= (uint)positions.Length ||
                (uint)c >= (uint)positions.Length || a==b || b==c || a==c) return false;
            used.Add(a); used.Add(b); used.Add(c);
            foreach (var edge in new[] { Edge(a,b), Edge(b,c), Edge(c,a) })
                edges[edge] = edges.GetValueOrDefault(edge) + 1;
        }
        var boundary = new HashSet<int>();
        foreach (var (edge, count) in edges)
        {
            if (count > 2) return false;
            if (count == 1) { boundary.Add(edge.Item1); boundary.Add(edge.Item2); }
        }
        Vector3 min = new(float.PositiveInfinity), max = new(float.NegativeInfinity);
        foreach (int i in used)
        {
            if (!Finite(positions[i]) || !Finite(normals[i]) || !float.IsFinite(uvs[i].X) || !float.IsFinite(uvs[i].Y)) return false;
            min = Vector3.Min(min,positions[i]); max = Vector3.Max(max,positions[i]);
        }
        float extent = (max-min).Length();
        if (!float.IsFinite(extent) || extent <= 0.0001f) return false;
        float size = extent * relativeCell;
        // Collapse only an actual interior edge, one at a time. A rejected edge
        // does not invalidate independent safe collapses elsewhere in the mesh.
        var triangles = (int[])source.Clone();
        var incident = new HashSet<int>[positions.Length];
        for (int i=0;i<incident.Length;i++) incident[i]=new();
        var alive = new bool[source.Length/3];
        var originalCross = new Vector3[alive.Length];
        for (int t=0;t<alive.Length;t++)
        {
            int k=t*3,a=source[k],b=source[k+1],c=source[k+2];
            var cross=Vector3.Cross(positions[b]-positions[a],positions[c]-positions[a]);
            if (!Finite(cross) || cross.LengthSquared()<1e-12f) return false;
            originalCross[t]=cross;
            alive[t]=true;
            incident[a].Add(t); incident[b].Add(t); incident[c].Add(t);
        }
        (int,int,int) Cell(int i)
        {
            var p=(positions[i]-min)/size;
            return ((int)p.X,(int)p.Y,(int)p.Z);
        }
        HashSet<int> Neighbors(int vertex)
        {
            var adjacent=new HashSet<int>();
            foreach (int t in incident[vertex])
                for (int k=t*3;k<t*3+3;k++)
                    if (triangles[k]!=vertex) adjacent.Add(triangles[k]);
            return adjacent;
        }
        float error=0;
        foreach (int i in used.OrderBy(i=>i))
        {
            // Fixed original boundary; bound work on unusually high-valence vertices.
            if (boundary.Contains(i) || incident[i].Count is 0 or >128) continue;
            var neighbors=Neighbors(i);
            foreach (int anchor in neighbors.OrderBy(v=>v))
            {
                if (anchor>=i || boundary.Contains(anchor) || incident[anchor].Count>128 ||
                    Cell(i)!=Cell(anchor) || Vector3.Dot(normals[i],normals[anchor])<0.95f ||
                    Vector2.DistanceSquared(uvs[i],uvs[anchor])>0.04f) continue;
                float displacement=Vector3.Distance(positions[i],positions[anchor]);
                if (!float.IsFinite(displacement) || displacement<=0) continue;
                var shared=incident[i].Where(incident[anchor].Contains).ToHashSet();
                if (shared.Count!=2) continue;
                var opposite=new HashSet<int>();
                foreach (int t in shared)
                    for (int k=t*3;k<t*3+3;k++)
                        if (triangles[k]!=i && triangles[k]!=anchor) opposite.Add(triangles[k]);
                var common=Neighbors(anchor);
                common.IntersectWith(neighbors);
                // Interior edge link condition: do not create nonmanifold edges.
                if (opposite.Count!=2 || !common.SetEquals(opposite)) continue;

                bool valid=true;
                var affected=incident[i].ToArray();
                var existing=new HashSet<(int,int,int)>();
                static (int,int,int) FaceKey(int a,int b,int c)
                {
                    if(a>b) (a,b)=(b,a);
                    if(b>c) (b,c)=(c,b);
                    if(a>b) (a,b)=(b,a);
                    return (a,b,c);
                }
                foreach (int t in incident[anchor])
                {
                    if (shared.Contains(t)) continue;
                    int k=t*3;
                    existing.Add(FaceKey(triangles[k],triangles[k+1],triangles[k+2]));
                }
                foreach (int t in affected)
                {
                    if (shared.Contains(t)) continue;
                    int k=t*3,a=triangles[k],b=triangles[k+1],c=triangles[k+2];
                    var previousCross=Vector3.Cross(positions[b]-positions[a],positions[c]-positions[a]);
                    if (a==i) a=anchor;
                    if (b==i) b=anchor;
                    if (c==i) c=anchor;
                    var cross=Vector3.Cross(positions[b]-positions[a],positions[c]-positions[a]);
                    if (!Finite(cross) || cross.LengthSquared()<1e-12f ||
                        Vector3.Dot(previousCross,cross)<=0 || Vector3.Dot(originalCross[t],cross)<=0 ||
                        !existing.Add(FaceKey(a,b,c))) { valid=false; break; }
                }
                if (!valid) continue;
                foreach (int t in affected)
                {
                    int k=t*3;
                    for (int j=k;j<k+3;j++) incident[triangles[j]].Remove(t);
                    if (shared.Contains(t)) { alive[t]=false; continue; }
                    for (int j=k;j<k+3;j++)
                    {
                        if (triangles[j]==i) triangles[j]=anchor;
                        incident[triangles[j]].Add(t);
                    }
                }
                error=MathF.Max(error,displacement);
                break;
            }
        }
        if (error<=0) return false;
        var output=new List<int>(source.Length);
        for (int t=0;t<alive.Length;t++)
            if (alive[t]) { int k=t*3; output.Add(triangles[k]); output.Add(triangles[k+1]); output.Add(triangles[k+2]); }
        if (output.Count<12 || output.Count>source.Length*0.85f) return false;
        result=new(output.ToArray(),error);
        return true;
    }
}
