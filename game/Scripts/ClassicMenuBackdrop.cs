using Godot;

namespace DeepSea.Game;

/// <summary>Procedural underwater skyline placeholder. Not the retail menu movie.</summary>
public partial class ClassicMenuBackdrop : Control
{
    private double _time;
    private double _accum;
    private VideoStreamPlayer? _movie;
    private double _movieGrace;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        CustomMinimumSize = new Vector2(390,500);
    }

    internal void RefreshMedia()
    {
        if(_movie is not null)
        {
            _movie.Stop();
            RemoveChild(_movie);
            _movie.QueueFree();
            _movie=null;
        }
        _movieGrace=0;
        if(ClassicLocalAssets.Movie is string path)
        {
            _movie=new VideoStreamPlayer { Stream=new VideoStreamTheora { File=path },Expand=true,Loop=true,
                VolumeDb=-80f,MouseFilter=MouseFilterEnum.Ignore };
            AddChild(_movie);
            _movie.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            if(IsVisibleInTree())_movie.Play();
        }
        QueueRedraw();
    }

    internal void StopMedia()=>_movie?.Stop();

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        if(_movie is not null)
        {
            _movieGrace+=Math.Clamp(delta,0,0.1);
            if(_movie.IsPlaying() || _movieGrace<2) return;
            RemoveChild(_movie); _movie.QueueFree(); _movie=null;
            QueueRedraw();
        }
        if(ClassicLocalAssets.Background is not null)return;
        _time += Math.Clamp(delta,0,0.1);
        _accum += delta;
        if (_accum < 1.0/24.0) return;
        _accum = 0;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float w=Size.X, h=Size.Y;
        if(ClassicLocalAssets.Background is { } texture)
        {
            DrawTextureRect(texture,new Rect2(Vector2.Zero,Size),false);
            return;
        }
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("102c33"));
        for(int i=0;i<18;i++)
        {
            float y=h*i/18;
            DrawRect(new Rect2(0,y,w,h/18+1),new Color(0.055f,0.14f+(17-i)*0.006f,0.18f+(17-i)*0.006f));
        }
        for(int i=0;i<8;i++)
        {
            float x=w*(0.05f+i*0.12f), width=w*0.10f;
            float top=h*(0.22f+((i*7)%5)*0.09f);
            DrawRect(new Rect2(x,top,width,h-top),new Color("101f24"));
            DrawRect(new Rect2(x+width*0.25f,top-h*0.055f,width*0.5f,h*0.06f),new Color("182c30"));
            for(int j=0;j<8;j++)
            {
                float wy=top+20+j*h*0.065f;
                if(wy>h-15) break;
                var glow=new Color(0.68f,0.51f,0.26f,0.25f+0.17f*(float)Math.Sin(_time*0.6+i+j));
                DrawRect(new Rect2(x+width*0.24f,wy,Math.Max(2,width*0.15f),h*0.022f),glow);
                DrawRect(new Rect2(x+width*0.62f,wy,Math.Max(2,width*0.15f),h*0.022f),glow);
            }
        }
        for(int i=0;i<18;i++)
        {
            float x=w*(0.05f+(i*37%90)/100f);
            float y=h*(1f-(float)((_time*(0.025+i%4*0.01)+i*0.173)%1));
            DrawCircle(new Vector2(x+3*(float)Math.Sin(_time+i),y),1.4f+i%3,new Color(0.55f,0.79f,0.76f,0.22f));
        }
        DrawRect(new Rect2(7,7,Math.Max(0,w-14),Math.Max(0,h-14)),ClassicMenuStyle.Gold,false,1);
        DrawRect(new Rect2(15,15,Math.Max(0,w-30),Math.Max(0,h-30)),new Color("725e40"),false,1);
    }
}
