using System.Numerics;

namespace Engine.Physics.ColliderTypes;

public class OBBCollider : Collider
{
    public override ColliderType colliderType {get; set;} = ColliderType.OBB;
    public Vector2 centre;
    public Vector2 halfSize;
    public float rotation;

    public OBBCollider(Vector2 centre, Vector2 halfSize, float rotation)
    {
        this.centre = centre;
        this.halfSize = halfSize;
        this.rotation = rotation;
    }

    public OBBCollider()
    {
        centre = Vector2.Zero;
        halfSize = Vector2.Zero;
        rotation = 0;
    }

    public static OBBCollider Zero = new();
}
