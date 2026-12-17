using Godot;

namespace DeepSea.Game;

/// <summary>Original Art Deco inspired UI styling; no retail images are bundled.</summary>
internal static class ClassicMenuStyle
{
    internal static readonly Color Gold = new("c9ae75");
    internal static readonly Color Ivory = new("f2e3c3");

    internal static StyleBoxFlat Frame(string fill = "10272c", string border = "907449")
    {
        return new StyleBoxFlat
        {
            BgColor = new Color(fill), BorderColor = new Color(border),
            BorderWidthTop = 2, BorderWidthBottom = 2, BorderWidthLeft = 2, BorderWidthRight = 2,
            ContentMarginLeft = 20, ContentMarginRight = 20,
            ContentMarginTop = 10, ContentMarginBottom = 10,
        };
    }

    internal static void LinkFocus(VBoxContainer parent)
    {
        var buttons=parent.GetChildren().OfType<Button>().Where(b=>!b.Disabled && b.Visible).ToArray();
        for(int i=0;i<buttons.Length;i++)
        {
            var b=buttons[i];
            b.FocusNeighborTop=b.GetPathTo(buttons[(i+buttons.Length-1)%buttons.Length]);
            b.FocusNeighborBottom=b.GetPathTo(buttons[(i+1)%buttons.Length]);
        }
    }

    internal static Button Action(string name, string text)
    {
        var button = new Button { Name = name, Text = text, CustomMinimumSize = new Vector2(300,44),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, FocusMode = Control.FocusModeEnum.All };
        button.AddThemeStyleboxOverride("normal", Frame("10272c","5b523c"));
        button.AddThemeStyleboxOverride("hover", Frame("3c463e","c9ae75"));
        button.AddThemeStyleboxOverride("pressed", Frame("5c5138","e3c88a"));
        button.AddThemeStyleboxOverride("focus", Frame("384039","e3c88a"));
        button.AddThemeStyleboxOverride("disabled", Frame("172429","413f36"));
        button.AddThemeColorOverride("font_color", Ivory);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeColorOverride("font_focus_color", Colors.White);
        button.AddThemeFontSizeOverride("font_size", 22);
        if(ClassicLocalAssets.Font is { } font) button.AddThemeFontOverride("font",font);
        button.Text=ClassicLocalAssets.Text(name,text);
        if(ClassicLocalAssets.Icon(name) is { } icon) button.Icon=icon;
        return button;
    }
}
