using System.Numerics;

namespace Engine.Objects;

public class Transform
{
    public DefaultBehaviour gameObject;
    public Vector2 position;
    public float rotation;
    public float scale;

    public Transform(DefaultBehaviour gameObject, Vector2? position = null, float? rotation = null, float? scale = null)
    {
        this.gameObject = gameObject;
        this.position = position ?? Vector2.Zero;
        this.rotation = rotation ?? 0f;
        this.scale = scale ?? 1f;
    }
}
