using System.Numerics;

namespace Engine.Physics.ColliderTypes;

public class AABBCollider : Collider
{
    public Vector2 halfSize;

    public AABBCollider(DefaultBehaviour gameObject, Vector2? halfSize = null, Vector2? offset = null)
        : base(gameObject)
    {
        this.gameObject = gameObject;
        this.halfSize = halfSize ?? new(50f, 50f);
        this.offset = offset ?? Vector2.Zero;
    }
}
