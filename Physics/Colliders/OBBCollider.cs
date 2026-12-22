using System.Numerics;

namespace Engine.Physics.ColliderTypes;

public class OBBCollider : Collider
{
    public Vector2 halfSize;
    public float rotation;

    public OBBCollider(DefaultBehaviour gameObject, Vector2? halfSize = null, float rotation = 0f)
        : base(gameObject)
    {
        this.gameObject = gameObject;
        this.halfSize = halfSize ?? Vector2.Zero;
        this.rotation = rotation;
    }
}
