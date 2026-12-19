using System.Numerics;

namespace Engine.Physics.ColliderTypes;

public class AABBCollider : Collider
{
    public override ColliderType colliderType {get; set;} = ColliderType.AABB;
    public Vector2 centre;
    public Vector2 halfSize;

    public AABBCollider(Vector2 centre, Vector2 halfSize)
    {
        this.centre = centre;
        this.halfSize = halfSize;
    }

    public AABBCollider()
    {
        centre = Vector2.Zero;
        halfSize = Vector2.Zero;
    }

    public static AABBCollider Zero => new();
}
