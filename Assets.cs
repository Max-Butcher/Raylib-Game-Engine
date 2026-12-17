using Raylib_cs;

namespace Engine;

public static class Assets
{
    public static Font tomorrowFont = Raylib.LoadFontEx("C:/Users/Max/Documents/Work/Personal/CodeProjects/C#/2DEngine/Assets/Tomorrow-Bold.ttf", 1024, null, 0);

    public static void LoadAssets()
    {
        Raylib.GenTextureMipmaps(ref tomorrowFont.Texture);
        Raylib.SetTextureFilter(tomorrowFont.Texture, TextureFilter.Bilinear);
    }
}
