using System.Numerics;
using Raylib_cs;
using Engine.Objects;
using Engine.Objects.ObjectTypes;

namespace Engine.Rendering;

public class Renderer
{
    public enum RenderLayer
    {
        Background = 0,
        Default = 1,
        Entities = 2,
        Player = 3,
        UI = 4
    }

    /// <summary>
    /// Renders all active <c>GameObject</c> instances in the scene
    /// <para>Objects are rendered in the following order:</para><para>RenderLayer</para><para>Transform.Position.Z</para><para>Random</para>
    /// </summary>
    public static void RenderAll()
    {
        List<DefaultBehaviour> renderQueue = DefaultBehaviour.allDefaultBehaviourObjs
            .OfType<DefaultBehaviour>()
            .Where(g => g.isActive)
            .OrderBy(g => g.renderLayer)
            .ThenBy(g => g.renderPriority)
            .ThenBy(g => Random.Shared.Next()) // To show z-fighting as flickering, remove for consistent overlap
            .ToList();

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);

        foreach (var obj in renderQueue)
        {
            RenderGameObject(obj);
        }

        Raylib.EndDrawing();
    }

    /// <summary>
    /// Finds the top left position to render an object of size <c>objSize</c> in the center of the screen
    /// </summary>
    private static Vector2 CentrePosition(Vector2 size, Vector2? pos = null)
    {
        Vector2 activePos = pos ?? Vector2.Zero;
        return new Vector2(Raylib.GetScreenCenter().X - (size.X / 2f) + activePos.X, Raylib.GetScreenCenter().Y - (size.Y / 2) - activePos.Y); // - activePos.Y so up is positive
    }

    /// <summary>
    /// Returns the size of the object when scaled to the window size
    /// </summary>
    private static Vector2 GetUniformSize(Vector2 size)
    {
        float uniformScale = GetUniformScale();
        return new Vector2(size.X * uniformScale, size.Y * uniformScale);
    }

    /// <summary>
    /// Returns the scale of the window compared to <c>defaultCanvasResolution</c>
    /// </summary>
    private static float GetUniformScale()
    {
        Vector2 screenScale = new(Raylib.GetScreenWidth() / EngineStats.defaultCanvasResolution.X, Raylib.GetScreenHeight() / EngineStats.defaultCanvasResolution.Y);
        return MathF.Min(screenScale.X, screenScale.Y);
    }

    /// <summary>
    /// Prints text to the screen
    /// </summary>
    public static void RenderText(string text, Vector2? pos = null, float fontSize = 128f, Font? font = null, float spacing = 2f, Color? color = null)
    {
        Color activeColor = color ?? Color.White;
        Font activeFont = font ?? Raylib.GetFontDefault();
        Vector2 screenScale = new(Raylib.GetScreenWidth() / EngineStats.defaultCanvasResolution.X, Raylib.GetScreenHeight() / EngineStats.defaultCanvasResolution.Y);
        float uniformScale = MathF.Min(screenScale.X, screenScale.Y);
        fontSize *= uniformScale;
        spacing *= uniformScale;
        Vector2 textSize = Raylib.MeasureTextEx(activeFont, text, fontSize, spacing);
        Vector2 activePos = pos != null ? CentrePosition(textSize, pos  * GetUniformScale()) : CentrePosition(textSize);
        Raylib.DrawTextEx(activeFont, text, activePos, fontSize, spacing, activeColor);
    }

    /// <summary>
    /// Prints a texture to the screen
    /// </summary>
    public static void RenderTexture(Texture2D texture, Vector2? pos = null, float rot = 0f, float scale = 1f, Color? tint = null)
    {
        Color activeColor = tint ?? Color.White;
        scale *= GetUniformScale();
        Vector2 activePos = pos != null ? CentrePosition(texture.Dimensions * scale, pos * GetUniformScale()) : CentrePosition(texture.Dimensions);
        Vector2 destinationSize = texture.Dimensions * scale;
        Rectangle source = new(0f, 0f, texture.Width, texture.Height);
        Rectangle destination = new(activePos.X, activePos.Y, destinationSize.X, destinationSize.Y);
        Vector2 origin = destinationSize * 0.5f;

        Raylib.DrawTexturePro(texture, source, destination, origin, rot, activeColor);
    }

    /// <summary>
    /// Prints a rectangle to the screen
    /// </summary>
    public static void RenderRectangle(Vector2 size, Vector2? pos = null, Color? color = null)
    {
        Vector2 activeSize = GetUniformSize(size);
        Color activeColor = color ?? Color.White;
        Vector2 activePos = pos != null ? CentrePosition(activeSize, pos * GetUniformScale()) : CentrePosition(activeSize);
        Raylib.DrawRectangleV(activePos, activeSize, activeColor);
    }

    /// <summary>
    /// Prints a circle to the screen
    /// </summary>
    public static void RenderCircle(float radius, Vector2? pos = null, Color? color = null)
    {
        float activeRadius = radius * GetUniformScale();
        Color activeColor = color ?? Color.White;
        Vector2 activePos = pos != null ? CentrePosition(new(0, 0), pos * GetUniformScale()) : CentrePosition(new(radius * 2, radius * 2));
        Raylib.DrawCircleV(activePos, activeRadius, activeColor);
    }

    /// <summary>
    /// Prints a squircle to the screen
    /// </summary>
    public static void RenderSquircle(Vector2 size, Vector2? pos = null, float roundness = 0.25f, int segments = 25, Color? color = null)
    {
        Vector2 activeSize = GetUniformSize(size);
        Vector2 activePos = pos != null ? CentrePosition(activeSize, pos  * GetUniformScale()) : CentrePosition(activeSize);
        Color activeColor = color ?? Color.White;
        Rectangle rec = new Rectangle(activePos.X, activePos.Y, activeSize.X, activeSize.Y);
        Raylib.DrawRectangleRounded(rec, roundness, segments, activeColor);
    }

    /// <summary>
    /// Prints a gradient rectangle to the screen, centered by default
    /// </summary>
    public static void RenderGradientRectangle(Vector2 size, Color topLeft, Color bottomLeft, Color topRight, Color bottomRight, Vector2? pos = null)
    {
        Vector2 activeSize = GetUniformSize(size);
        Vector2 activePos = pos != null ? CentrePosition(activeSize, pos  * GetUniformScale()) : CentrePosition(activeSize);
        Rectangle rec = new Rectangle(activePos.X, activePos.Y, activeSize.X, activeSize.Y);
        Raylib.DrawRectangleGradientEx(rec, topLeft, bottomLeft, topRight, bottomRight);
    }

    /// <summary>
    /// Renders a <c>GameObject</c> to the screen based on its type
    /// </summary>
    public static void RenderGameObject(object gameObject)
    {
        switch (gameObject)
        {
            case GameImage g:
                RenderTexture(g.image, g.transform.position, g.transform.rotation, g.transform.scale, g.tint);
                break;
            case GameText g:
                RenderText(g.text, g.transform.position, g.fontSize, g.font, g.spacing, g.color);
                break;
            case GameCircle g:
                RenderCircle(g.radius, g.transform.position, g.color);
                break;
            case GameRectangle g:
                RenderRectangle(g.size, g.transform.position, g.color);
                break;
            case GameRectangleGradient g:
                RenderGradientRectangle(g.size, g.topLeft, g.bottomLeft, g.topRight, g.bottomRight, g.transform.position);
                break;
            case GameSquircle g:
                RenderSquircle(g.size, g.transform.position, g.roundness, g.segments, g.color);
                break;
        }
    }
}
