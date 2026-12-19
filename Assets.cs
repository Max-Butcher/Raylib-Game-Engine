using Raylib_cs;
using System.Numerics;
using Engine.Rendering;
using Engine.Objects.ObjectTypes;
using Engine.Physics;

namespace Engine;

public static class Assets
{
    public static void UnloadAssets()
    {
        Raylib.UnloadFont(tomorrowFont);
    }

    private static string GetAssetFilePath(string ExplorerFilePath)
    {
        return Path.Combine(Environment.CurrentDirectory, ExplorerFilePath);
    }

    public static Font tomorrowFont = Raylib.LoadFontEx(GetAssetFilePath("Assets/Tomorrow-Bold.ttf"), 1024, null, 0);

    public static void LoadAssets()
    {
        Raylib.GenTextureMipmaps(ref tomorrowFont.Texture);
        Raylib.SetTextureFilter(tomorrowFont.Texture, TextureFilter.Bilinear);

        GameRectangleGradient backgroundGradient = new(new Vector2(1920,1080), Color.Red, Color.Orange, Color.Green, Color.Blue);
        backgroundGradient.renderLayer = Renderer.RenderLayer.Background;

        GameRectangle rectangle = new(new Vector2(400, 400), Color.Blue);
        rectangle.Transform.position = new(-400, -200, 1);

        GameImage gameImage = new(GetAssetFilePath("Assets/TempLogo.png"));
        gameImage.Transform.position = new(300, 300, 2);
        gameImage.Transform.scale = 0.25f;

        GameText gameText = new("Hello World");
        gameText.renderLayer = Renderer.RenderLayer.UI;
    }
}
