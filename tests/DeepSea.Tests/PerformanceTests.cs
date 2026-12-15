using DeepSea.Core;

namespace DeepSea.Tests;

internal static class PerformanceTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        var low=RenderBudget.FromName("very-low");
        check("openbs_very_low",low.ShadowedLights==0&&!low.AmbientOcclusion&&!low.Reflections&&!low.VolumetricFog&&!low.Bloom&&!low.GlobalIllumination,null);
        check("openbs_scale_auto",RuntimeTuning.RenderScale("auto","very-low")==0.5f&&RuntimeTuning.RenderScale(null,"balanced")==1f,null);
        check("openbs_scale_override",RuntimeTuning.RenderScale("100","very-low")==1f&&RuntimeTuning.RenderScale("70","quality")==0.7f,null);
        check("openbs_profile_stable",RuntimeTuning.ProfileIndex("very-low")==3&&RuntimeTuning.ProfileIndex("quality")==2,null);
        var cache=new WeightedLru<string>(2,10);
        cache.Put("a","A",4);cache.Put("b","B",4);cache.TryGetValue("a",out _);cache.Put("c","C",4);
        check("openbs_audio_lru",cache.Count==2&&cache.TryGetValue("a",out _)&&!cache.TryGetValue("b",out _)&&cache.Evictions==1,null);
        cache.Put("d","D",9);
        check("openbs_audio_weight",cache.Count==1&&cache.Weight==9,null);
        cache.Put("huge","H",11);
        check("openbs_audio_oversize",cache.Count==1&&!cache.TryGetValue("huge",out _),null);
        cache.Clear();check("openbs_audio_clear",cache.Count==0&&cache.Weight==0,null);
        var requests=new LatestRequest<int>();long first=requests.Begin(1),second=requests.Begin(1);
        check("openbs_audio_latest",!requests.IsCurrent(1,first)&&requests.IsCurrent(1,second),null);
        requests.Clear();check("openbs_audio_map_reset",!requests.IsCurrent(1,second)&&requests.Begin(1)!=second,null);
        var timing=new FrameTimingWindow();timing.Add(0.01);timing.Add(0.05);timing.Add(double.NaN);
        var t=timing.Snapshot();
        check("openbs_frame_hitch",t.Count==2&&t.MeanMs==30&&t.P95Ms==50&&t.SlowFrames==1,null);
        for(int i=0;i<120;i++) timing.Add(0.02);
        check("openbs_frame_window",timing.Snapshot().Count==120&&timing.Snapshot().P95Ms==20,null);
        timing.Reset();check("openbs_frame_reset",timing.Snapshot().Count==0,null);
    }
}
