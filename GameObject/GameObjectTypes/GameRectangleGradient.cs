using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public class GameRectangleGradient : GameObject
{
    public Vector2 size;
    public Color topLeft;
    public Color bottomLeft;
    public Color topRight;
    public Color bottomRight;

    public GameRectangleGradient(Vector2? size = null, Color? topLeft = null, Color? bottomLeft = null, Color? topRight = null, Color? bottomRight = null)
    {
        this.size = size ?? Vector2.One;
        this.topLeft = topLeft ?? Color.White;
        this.bottomLeft = bottomLeft ?? Color.White;
        this.topRight = topRight ?? Color.White;
        this.bottomRight = bottomRight ?? Color.White;
    }
}
