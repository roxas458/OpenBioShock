using DeepSea.Core;
using DeepSea.Packages;
using System.Buffers.Binary;
using System.IO.Compression;

namespace DeepSea.Tests;

internal static class StreamingTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        string folder=Directory.CreateTempSubdirectory("openbs-stream-").FullName;
        try
        {
            string path=Path.Combine(folder,"bytes.bin");
            byte[] bytes=Enumerable.Range(0,1024).Select(i=>(byte)(i%251)).ToArray();
            File.WriteAllBytes(path,bytes);
            using var memory=new PackageByteSource(path,2048);
            using var disk=new PackageByteSource(path,0);
            check("openbs_stream_modes",!memory.IsFileBacked&&disk.IsFileBacked,null);
            check("openbs_stream_equal",disk.Read(99,800).SequenceEqual(memory.Read(99,800)),null);
            check("openbs_stream_end",disk.Read(1024,0).Length==0,null);
            bool rejected=false;
            try { disk.Read(1023,2); } catch(InvalidDataException) { rejected=true; }
            check("openbs_stream_bounds",rejected,null);
            bool parallel=ParallelEnumerable.Range(0,64).All(i=>disk.Read(i,64).SequenceEqual(bytes.AsSpan(i,64).ToArray()));
            check("openbs_stream_parallel",parallel,null);

            string pkg=Path.Combine(folder,"Fixture.bsm");
            byte[] header=new byte[64];
            void W(int p,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(p),n);
            W(0,UnrealPackage.Magic);W(4,(56u<<16)|141u);W(16,64);W(24,64);W(32,64);
            using(var output=File.Create(pkg))
            {
                output.Write(header);
                output.SetLength(PackageByteSource.MemoryThreshold+1);
                output.Position=PackageByteSource.MemoryThreshold-3;
                output.Write(new byte[]{1,2,3,4});
            }
            var large=new UnrealPackage(pkg);
            check("openbs_stream_package_large",large.UsesFileBackedStorage&&large.ReadVirtual(PackageByteSource.MemoryThreshold-3,4).SequenceEqual(new byte[]{1,2,3,4}),null);
            string compressed=Path.Combine(folder,"Compressed.bsm");
            byte[] chunk=Enumerable.Range(0,128).Select(i=>(byte)i).ToArray();
            using var packed=new MemoryStream();
            using(var z=new ZLibStream(packed,CompressionLevel.Fastest,true)) z.Write(chunk);
            W(8,UnrealPackage.FlagCompressed);W(56,1);W(60,64);
            using(var output=File.Create(compressed))
            {
                output.Write(header);
                Span<byte> len=stackalloc byte[4];
                BinaryPrimitives.WriteInt32LittleEndian(len,(int)packed.Length);
                output.Write(len);output.Write(packed.ToArray());
                output.SetLength(PackageByteSource.MemoryThreshold+1);
            }
            var zip=new UnrealPackage(compressed);
            check("openbs_stream_compressed",zip.UsesFileBackedStorage&&zip.ReadVirtual(56,128).SequenceEqual(chunk),null);
        }
        finally { Directory.Delete(folder,true); }
        var v=new[]{new System.Numerics.Vector3(1,1,1),new System.Numerics.Vector3(2,1,1),new System.Numerics.Vector3(1,2,1)};
        var surf=new BspRenderSurface(BspGroupKind.Architecture,1,0,v,v,new System.Numerics.Vector2[3],new[]{0,1,2});
        var merged=BspRenderBatcher.Merge(new[]{surf,surf});
        check("openbs_bsp_merge_indices",merged.Vertices.Length==6&&merged.Indices.SequenceEqual(new[]{0,1,2,3,4,5}),null);
        check("openbs_bsp_preserves_input",surf.Vertices.Length==3&&surf.Indices.SequenceEqual(new[]{0,1,2}),null);
        check("openbs_bsp_unknown_material",BspRenderBatcher.Batch(new[]{surf,surf},new Dictionary<int,ResolvedMaterial>()).Count==2,null);
        var clock=new PoseUpdateClock();
        check("openbs_pose_first",clock.ShouldSample(0.01f,true),null);
        check("openbs_pose_throttle",!clock.ShouldSample(0.02f,true)&&!clock.ShouldSample(0.02f,true),null);
        check("openbs_pose_elapsed",clock.ShouldSample(0.03f,true),null);
        check("openbs_pose_near",clock.ShouldSample(0.001f,false),null);
        check("openbs_pose_reenter",clock.ShouldSample(0.001f,true),null);
    }
}
