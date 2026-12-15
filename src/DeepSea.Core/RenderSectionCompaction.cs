namespace DeepSea.Core;

/// <summary>Compact render-only indexed sections without changing triangle order or attributes.</summary>
public static class RenderSectionCompaction
{
    public static bool TryCompact<TPosition, TNormal, TUv>(
        TPosition[] positions, TNormal[] normals, TUv[] uvs, int[] indices,
        out (TPosition[] Positions, TNormal[] Normals, TUv[] Uvs, int[] Indices) compact)
    {
        compact = (positions, normals, uvs, indices);
        int count = positions.Length;
        if (count == 0 || normals.Length != count || uvs.Length != count ||
            indices.Length == 0 || indices.Length % 3 != 0) return false;

        // A dense map bounds scratch memory and avoids per-vertex dictionary objects.
        var remap = new int[count];
        Array.Fill(remap, -1);
        int unique = 0;
        foreach (int index in indices)
        {
            if ((uint)index >= (uint)count) return false;
            if (remap[index] < 0) remap[index] = unique++;
        }
        // Avoid allocating replacement arrays for marginal savings.
        if (unique >= count || (long)unique * 4 > (long)count * 3) return false;

        var p = new TPosition[unique];
        var n = new TNormal[unique];
        var u = new TUv[unique];
        var ix = new int[indices.Length];
        for (int i = 0; i < count; i++)
        {
            int target = remap[i];
            if (target < 0) continue;
            p[target] = positions[i];
            n[target] = normals[i];
            u[target] = uvs[i];
        }
        for (int i = 0; i < ix.Length; i++) ix[i] = remap[indices[i]];
        compact = (p, n, u, ix);
        return true;
    }
}
