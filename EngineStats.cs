using System.Numerics;

namespace Engine;

public static class EngineStats
{
    /// <summary>
    /// The rate per second at which <c>FixedUpdate()</c> is called
    /// </summary>
    public const float fixedUpdateRate = 60f;

    /// <summary>
    /// The resolution of the canvas
    /// </summary>
    public static Vector2 defaultCanvasResolution = new(1920, 1080);
}
