using DeepSea.Core;
using System.Numerics;
namespace DeepSea.Tests;

internal static class AdaptiveRenderingTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        var controller = new AdaptiveRenderScale(false,60);
        check("obs_adaptive_start",controller.Scale==1f,null);
        for(int i=0;i<120;i++) controller.Observe(0.025);
        check("obs_adaptive_down",controller.Scale<1f,null);
        for(int i=0;i<500;i++) controller.Observe(0.025);
        check("obs_adaptive_floor",controller.Scale==0.5f,null);
        for(int i=0;i<1000;i++) controller.Observe(1.0/60);
        check("obs_adaptive_recover",controller.Scale==1f,null);
        var mobile=new AdaptiveRenderScale(true,30);
        for(int i=0;i<400;i++) mobile.Observe(1.0/30);
        check("obs_adaptive_mobile_ceiling",mobile.Scale==0.85f,null);
        for(int i=0;i<100;i++) mobile.Observe(1);
        check("obs_adaptive_hitch_reject",mobile.Scale==0.85f,null);
        check("obs_adaptive_launcher_indices",RuntimeTuning.ProfileIndex("mobile-preview")==4 && RuntimeTuning.ScaleIndex("adaptive")==5,null);
        check("obs_adaptive_initial_scale",RuntimeTuning.RenderScale("adaptive","mobile-preview")==0.85f,null);
        check("obs_adaptive_particles",GeometryRenderPolicy.FallbackParticles(18,true)==12 && GeometryRenderPolicy.FallbackParticles(18,false)==18,null);
        check("obs_adaptive_instancing",GeometryRenderPolicy.InstanceMin(true)==2 && GeometryRenderPolicy.InstanceMin(false)==3,null);

        const int n=12;
        var vertices=new Vector3[n*n];
        var normals=Enumerable.Repeat(Vector3.UnitZ,n*n).ToArray();
        var uv=new Vector2[n*n];
        var indices=new List<int>();
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
        {
            int i=y*n+x;
            vertices[i]=new Vector3(x,y,0);
            uv[i]=new Vector2(x/(float)(n-1),y/(float)(n-1));
            if(x<n-1 && y<n-1) indices.AddRange(new[]{i,i+1,i+n,i+1,i+n+1,i+n});
        }
        int[] original=indices.ToArray();
        int[] snapshot=(int[])original.Clone();
        bool ok=StaticLodSimplifier.TrySimplify(vertices,normals,uv,original,0.16f,out var result);
        check("obs_lod_grid_reduction",ok && result.Indices.Length<original.Length,null);
        check("obs_lod_valid_indices",ok && result.Indices.All(i=>i>=0 && i<vertices.Length) && result.Indices.Length%3==0,null);
        check("obs_lod_preserves_input",original.SequenceEqual(snapshot),null);
        static HashSet<(int,int)> BoundaryEdges(int[] faces)
        {
            var counts=new Dictionary<(int,int),int>();
            for(int i=0;i<faces.Length;i+=3)
                for(int j=0;j<3;j++)
                {
                    int a=faces[i+j],b=faces[i+(j+1)%3];
                    var edge=(Math.Min(a,b),Math.Max(a,b));
                    counts[edge]=counts.GetValueOrDefault(edge)+1;
                }
            return counts.Where(pair=>pair.Value==1).Select(pair=>pair.Key).ToHashSet();
        }
        check("obs_lod_boundary_preserved",ok && BoundaryEdges(original).SetEquals(BoundaryEdges(result.Indices)),null);
        check("obs_lod_winding_preserved",ok && Enumerable.Range(0,result.Indices.Length/3).All(t=>
        {
            int k=t*3;
            return Vector3.Cross(vertices[result.Indices[k+1]]-vertices[result.Indices[k]],
                vertices[result.Indices[k+2]]-vertices[result.Indices[k]]).Z>0;
        }),null);
        check("obs_lod_deterministic",ok && StaticLodSimplifier.TrySimplify(vertices,normals,uv,original,0.16f,out var again) &&
            result.Indices.SequenceEqual(again.Indices) && result.Error==again.Error,null);
        check("obs_lod_invalid_index",!StaticLodSimplifier.TrySimplify(vertices,normals,uv,original.Select((v,i)=>i==0?-1:v).ToArray(),0.16f,out _),null);
        check("obs_lod_small_surface",!StaticLodSimplifier.TrySimplify(vertices,normals,uv,new[]{0,1,2},0.16f,out _),null);
        check("obs_lod_invalid_cell",!StaticLodSimplifier.TrySimplify(vertices,normals,uv,original,float.NaN,out _),null);
    }
}
