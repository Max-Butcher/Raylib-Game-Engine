using System.Numerics;

namespace Engine.Physics.ColliderTypes;

public class CircleCollider : Collider
{
    public float radius;

    public CircleCollider(DefaultBehaviour gameObject, float radius = 100f, Vector2? offset = null)
        : base(gameObject)
    {
        this.gameObject = gameObject;
        this.radius = radius;
        this.offset = offset ?? Vector2.Zero;
    }
}
