using DeepSea.Core;
using System.Numerics;

namespace DeepSea.Tests;

internal static class MobileRuntimeTests
{
    internal static void Run(Action<string,bool,string?> check)
    {
        var touch = new MobileTouchState();
        check("obs_touch_move_zone",touch.Begin(1,new(.15f,.65f))==MobileTouchRole.Move,null);
        check("obs_touch_look_zone",touch.Begin(2,new(.55f,.45f))==MobileTouchRole.Look,null);
        check("obs_touch_independent",touch.Drag(1,new(.25f,.65f))==MobileTouchRole.Move && touch.Move.X>.7f && touch.Drag(2,new(.56f,.45f))==MobileTouchRole.Look,null);
        check("obs_touch_duplicate",touch.Begin(3,new(.15f,.65f))==MobileTouchRole.None,null);
        check("obs_touch_release_look",touch.EndAndCheck(2),null);
        check("obs_touch_jump",touch.Begin(4,new(.9f,.9f))==MobileTouchRole.Jump && touch.Jump,null);
        check("obs_touch_crouch",touch.Begin(5,new(.75f,.9f))==MobileTouchRole.Crouch && touch.Crouch,null);
        touch.End(1);
        check("obs_touch_release_move",touch.Move==Vector2.Zero && touch.Jump && touch.Crouch,null);
        touch.Reset();
        check("obs_touch_reset",touch.Move==Vector2.Zero && !touch.Jump && !touch.Crouch,null);
        check("obs_touch_bad_input",touch.Begin(1,new(float.NaN,0))==MobileTouchRole.None && touch.Begin(-1,new(.2f,.7f))==MobileTouchRole.None,null);
        check("obs_touch_pause",MobileTouchState.Classify(new(.95f,.05f))==MobileTouchRole.Pause,null);
        check("obs_touch_use",MobileTouchState.Classify(new(.9f,.7f))==MobileTouchRole.Interact,null);
        check("obs_mobile_audio_cache",MobileRuntimePolicy.PcmCacheBytes(true)==24*MobileRuntimePolicy.MiB && MobileRuntimePolicy.EmbeddedCacheBytes(true)==12*MobileRuntimePolicy.MiB,null);
        check("obs_mobile_audio_queue",MobileRuntimePolicy.DecodeSlots(true)==1 && MobileRuntimePolicy.OptionalQueue(true)==24 && MobileRuntimePolicy.TotalQueue(true)==64,null);
        check("obs_mobile_audio_desktop",MobileRuntimePolicy.DecodeSlots(false)==2 && MobileRuntimePolicy.PcmCacheBytes(false)==48*MobileRuntimePolicy.MiB && MobileRuntimePolicy.OptionalQueue(false)==64,null);
        check("obs_mobile_audio_trim",MobileRuntimePolicy.RetainedPcmBytes(true,24*MobileRuntimePolicy.MiB)==8*MobileRuntimePolicy.MiB,null);
        check("obs_mobile_pause_owner",MobileRuntimePolicy.OwnsBackgroundPause(false,false) && MobileRuntimePolicy.OwnsBackgroundPause(true,true),null);
        check("obs_mobile_existing_pause",!MobileRuntimePolicy.OwnsBackgroundPause(true,false),null);
        check("obs_mobile_texture_preference",MobileRuntimePolicy.PreferredTextureFamily("Android")=="ETC2" && MobileRuntimePolicy.PreferredTextureFamily("iOS")=="ASTC",null);
    }

    private static bool EndAndCheck(this MobileTouchState state,int id)
    {
        state.End(id);
        return state.Move.X>.7f && !state.Has(MobileTouchRole.Look);
    }
}
