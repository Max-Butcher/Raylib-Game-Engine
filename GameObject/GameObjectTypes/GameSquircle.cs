using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public class GameSquircle : GameObject
{
    public Vector2 size;
    public float roundness;
    public int segments;
    public Color color;

    public GameSquircle(Vector2? size = null, float roundness = 0.25f, int segments = 25, Color? color = null)
    {
        this.size = size ?? Vector2.One;
        this.roundness = roundness;
        this.segments = segments;
        this.color = color ?? Color.White;
    }
}
