using Raylib_cs;
using System.Numerics;

namespace Engine;

public static class Assets
{
    public static Font tomorrowFont = Raylib.LoadFontEx("C:/Users/Max/Documents/Work/Personal/CodeProjects/C#/2DEngine/Assets/Tomorrow-Bold.ttf", 1024, null, 0);

    public static void LoadAssets()
    {
        Raylib.GenTextureMipmaps(ref tomorrowFont.Texture);
        Raylib.SetTextureFilter(tomorrowFont.Texture, TextureFilter.Bilinear);

        GameRectangleGradient backgroundGradient = new(new Vector2(1920,1080), Color.Red, Color.Orange, Color.Green, Color.Blue);
        backgroundGradient.renderLayer = Renderer.RenderLayer.Background;

        GameText gameText = new("Hello World");
        gameText.renderLayer = Renderer.RenderLayer.UI;

        GameRectangle rectangle = new(new Vector2(400, 400), Color.Blue);
        rectangle.Transform.position = new(-400, -200, 1);

        GameImage gameImage = new("C:/Users/Max/Documents/Work/Personal/CodeProjects/C#/2DEngine/Assets/TempLogo.png");
        gameImage.Transform.position = new(300, 300, 2);
        gameImage.Transform.scale = 0.25f;
    }
}
