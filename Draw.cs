using System.Numerics;
using Raylib_cs;

namespace SnakeGame;

internal static class Draw
{
    private static Vector2 CentrePosition(Vector2 objSize)
    {
        return new Vector2(Raylib.GetScreenCenter().X - (objSize.X / 2f), Raylib.GetScreenCenter().Y - (objSize.Y / 2));
    }

    /// <summary>
    /// Prints text to the screen, centered by default
    /// </summary>
    public static void DrawText(string text, Vector2? pos = null, float fontSize = 100f, Font? font = null, float spacing = 2f, Color? color = null)
    {
        Color activeColor = color ?? Color.White;
        Font activeFont = font ?? Assets.tomorrowFont;
        Vector2 activePos = pos ?? CentrePosition(Raylib.MeasureTextEx(activeFont, text, fontSize, spacing));

        Raylib.DrawTextEx(activeFont, text, activePos, fontSize, spacing, activeColor);
    }

    /// <summary>
    /// Prints a texture to the screen, centered by default
    /// </summary>
    public static void DrawTexture(Texture2D texture, Vector2? pos = null, float rot = 0f, float scale = 1f, Color? tint = null)
    {
        Color activeColor = tint ?? Color.White;
        Vector2 activePos = pos ?? CentrePosition(texture.Dimensions);

        Raylib.DrawTextureEx(texture, activePos, rot, scale, activeColor);
    }
}
