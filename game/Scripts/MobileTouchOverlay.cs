using Godot;
using DeepSea.Core;

namespace DeepSea.Game;

/// <summary>Touch hints in normalized viewport coordinates; all input is routed centrally.</summary>
public partial class MobileTouchOverlay : Control
{
    internal MobileSafeRect SafeRect { get; private set; } = MobileSafeRect.Full;

    internal bool RefreshSafeArea()
    {
        var next=MobileSafeRect.Full;
        if (MobileRenderingPolicy.MobilePlatform(OS.GetName()))
        {
            var screen=DisplayServer.ScreenGetSize(); var safe=DisplayServer.GetDisplaySafeArea();
            next=MobileSafeRect.FromPixels(screen.X,screen.Y,safe.Position.X,safe.Position.Y,safe.Size.X,safe.Size.Y);
        }
        if (next==SafeRect) return false;
        SafeRect=next;
        AnchorLeft=next.Origin.X; AnchorTop=next.Origin.Y;
        AnchorRight=next.Origin.X+next.Size.X; AnchorBottom=next.Origin.Y+next.Size.Y;
        OffsetLeft=OffsetTop=OffsetRight=OffsetBottom=0;
        return true;
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddHint("MOVE",0.02f,0.55f,0.25f,0.72f);
        AddHint("LOOK / DRAG",0.47f,0.55f,0.68f,0.68f);
        AddHint("PAUSE",0.88f,0.01f,0.99f,0.14f);
        AddHint("NEXT",0.84f,0.16f,0.99f,0.28f);
        AddHint("SECONDARY",0.84f,0.30f,0.99f,0.45f);
        AddHint("PRIMARY",0.84f,0.47f,0.99f,0.62f);
        AddHint("USE",0.84f,0.64f,0.99f,0.79f);
        AddHint("CROUCH",0.67f,0.81f,0.82f,0.98f);
        AddHint("JUMP",0.84f,0.81f,0.99f,0.98f);
        RefreshSafeArea();
    }

    private void AddHint(string title,float left,float top,float right,float bottom)
    {
        var panel = new ColorRect
        {
            Color = new Color(0.06f,0.12f,0.15f,0.46f),
            MouseFilter = MouseFilterEnum.Ignore,
            AnchorLeft=left, AnchorTop=top, AnchorRight=right, AnchorBottom=bottom,
            OffsetLeft=3, OffsetTop=3, OffsetRight=-3, OffsetBottom=-3
        };
        AddChild(panel);
        var label = new Label
        {
            Text=title, MouseFilter=MouseFilterEnum.Ignore,
            HorizontalAlignment=HorizontalAlignment.Center,
            VerticalAlignment=VerticalAlignment.Center
        };
        label.AddThemeFontSizeOverride("font_size",22);
        label.AddThemeColorOverride("font_color",new Color("fff3dc"));
        panel.AddChild(label);
        label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }
}
