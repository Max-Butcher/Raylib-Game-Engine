using Raylib_cs;

namespace SnakeGame;

public static class Assets
{
    public static Font tomorrowFont;
    public static Texture2D texture1;

    public static void LoadAssets()
    {
        Font tomorrowFont = Raylib.LoadFontEx("../SnakeGame/Assets/Tomorrow-Bold.ttf", 1000, null, 0);
        Raylib.GenTextureMipmaps(ref tomorrowFont.Texture);
        Raylib.SetTextureFilter(tomorrowFont.Texture, TextureFilter.Bilinear);

        texture1 = Raylib.LoadTexture("../SnakeGame/Assets/TempLogo.png");
    }
}
