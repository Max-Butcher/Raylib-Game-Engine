using System.Numerics;

namespace Engine.Physics.ColliderTypes;

public class CircleCollider : Collider
{
    public override ColliderType colliderType {get; set;} = ColliderType.Circle;
    public Vector2 centre;
    public float radius;

    public CircleCollider(Vector2 centre, float radius)
    {
        this.centre = centre;
        this.radius = radius;
    }

    public CircleCollider()
    {
        centre = Vector2.Zero;
        radius = 0;
    }

    public static CircleCollider Zero = new();
}
