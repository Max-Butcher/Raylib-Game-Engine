using System.Numerics;

namespace Engine.Objects;

public class Transform
{
    public Vector3 position;
    public float rotation;
    public float scale;

    public Transform(Vector3? position = null, float? rotation = null, float? scale = null)
    {
        this.position = position ?? Vector3.Zero;
        this.rotation = rotation ?? 0f;
        this.scale = scale ?? 1f;
    }

    public Transform()
    {
        position = Vector3.Zero;
        rotation = 0f;
        scale = 1f;
    }

    public static Transform Default => new();

    public Vector2 PositionVector2()
    {
        return new Vector2(position.X, position.Y);
    }
}
