using System.Numerics;

namespace Engine;

public class Transform
{
    public Vector3 position;
    public float rotation = 0f;
    public float scale = 1f;

    public Transform(Vector3? position = null, float? rotation = null, float? scale = null)
    {
        this.position = position ?? Vector3.Zero;
        this.rotation = rotation ?? 0f;
        this.scale = scale ?? 1f;
    }

    public static Transform Default => new Transform(Vector3.Zero, 0f, 1f);

    public Vector2 PositionVector2()
    {
        return new Vector2(position.X, position.Y);
    }
}
