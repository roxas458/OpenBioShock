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
        var groups = new Dictionary<(int,int,int),int>();
        var remap = Enumerable.Range(0,positions.Length).ToArray();
        float error=0;
        foreach (int i in used.OrderBy(i=>i))
        {
            if (boundary.Contains(i)) continue;
            var p = (positions[i]-min)/size;
            var key = ((int)p.X,(int)p.Y,(int)p.Z);
            if (!groups.TryGetValue(key,out int anchor)) { groups[key]=i; continue; }
            // Keep hard normal and UV discontinuities out of the cluster.
            if (Vector3.Dot(normals[i],normals[anchor]) < 0.95f ||
                Vector2.DistanceSquared(uvs[i],uvs[anchor]) > 0.04f) continue;
            remap[i]=anchor;
            error=MathF.Max(error,Vector3.Distance(positions[i],positions[anchor]));
        }
        if (error <= 0) return false;
        var output = new List<int>(source.Length);
        for (int i=0;i<source.Length;i+=3)
        {
            int a=remap[source[i]], b=remap[source[i+1]], c=remap[source[i+2]];
            if (a==b || b==c || a==c) continue;
            Vector3 oldCross=Vector3.Cross(positions[source[i+1]]-positions[source[i]],positions[source[i+2]]-positions[source[i]]);
            Vector3 newCross=Vector3.Cross(positions[b]-positions[a],positions[c]-positions[a]);
            if (Vector3.Dot(oldCross,newCross)<=0 || newCross.LengthSquared()<1e-12f) return false;
            output.Add(a); output.Add(b); output.Add(c);
        }
        if (output.Count < 12 || output.Count > source.Length * 0.85f) return false;
        result = new(output.ToArray(),error);
        return true;
    }
}
