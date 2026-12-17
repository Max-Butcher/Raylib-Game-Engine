using Raylib_cs;
using System.Numerics;

namespace Engine;

public class GameRectangle : GameObject
{
    public Vector2 size;
    public Color color;

    public GameRectangle(Vector2? size = null, Color? color = null)
    {
        this.size = size ?? Vector2.One;
        this.color = color ?? Color.White;
    }
}
