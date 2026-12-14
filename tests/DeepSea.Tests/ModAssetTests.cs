using DeepSea.Packages;
using DeepSea.Core;
using System.Buffers.Binary;
using System.Text;

namespace DeepSea.Tests;

internal static class ModAssetTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        byte[] Glb(string json)
        {
            json=json.PadRight((json.Length+3)/4*4);
            var b=new byte[28+json.Length+4];
            void W(int p,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(p),n);
            W(0,0x46546C67);W(4,2);W(8,(uint)b.Length);W(12,(uint)json.Length);W(16,0x4E4F534A);
            Encoding.UTF8.GetBytes(json).CopyTo(b,20);W(20+json.Length,4);W(24+json.Length,0x004E4942);
            return b;
        }
        const string fixture="{\"asset\":{\"version\":\"2.0\"},\"buffers\":[{\"byteLength\":4}],\"meshes\":[{}],\"nodes\":[{\"mesh\":0}]}";
        check("openbs_glb_subset_header",ModAssetRules.ValidGlb(Glb(fixture)),null);
        check("openbs_glb_external_rejected",!ModAssetRules.ValidGlb(Glb(fixture.Replace("\"byteLength\":4","\"byteLength\":4,\"uri\":\"external.bin\""))),null);
        check("openbs_glb_extension_rejected",!ModAssetRules.ValidGlb(Glb(fixture.Replace("\"mesh\":0","\"mesh\":0,\"extensions\":{}"))),null);
        check("openbs_glb_short_rejected",!ModAssetRules.ValidGlb(new byte[8]),null);
        check("openbs_prop_invalid",!ModAssetRules.ValidPlacement(float.NaN,0,0,1)&&!ModAssetRules.ValidPlacement(0,0,0,0),null);
        byte[] wav=new byte[46];
        void W(int p,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(wav.AsSpan(p),n);
        void S(int p,ushort n)=>BinaryPrimitives.WriteUInt16LittleEndian(wav.AsSpan(p),n);
        "RIFF"u8.CopyTo(wav);W(4,38);"WAVEfmt "u8.CopyTo(wav.AsSpan(8));W(16,16);S(20,1);S(22,1);W(24,8000);W(28,16000);S(32,2);S(34,16);"data"u8.CopyTo(wav.AsSpan(36));W(40,2);
        check("openbs_wav_pcm",ModAssetRules.ValidWav(wav),null);
        S(20,3);check("openbs_wav_non_pcm",!ModAssetRules.ValidWav(wav),null);
        var a=new[]{("a","1"),("b","2")};
        check("openbs_mod_signature_order",ModAssetRules.Signature(a,false)!=ModAssetRules.Signature(a.Reverse(),false),null);
        check("openbs_mod_signature_scripts",ModAssetRules.Signature(a,false)!=ModAssetRules.Signature(a,true),null);
        check("openbs_save_event",ModLua.Run("return openbs_event","m","id","save_loaded").Message=="save_loaded",null);
    }
}
