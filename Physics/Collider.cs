using System.Numerics;

namespace Engine.Physics;

public abstract class Collider
{
    public bool isActive = false;
    public DefaultBehaviour gameObject{get; set;}
    public Vector2 offset {get; set;} = Vector2.Zero;
    public Vector2 centre {get => gameObject.transform.position + offset;}

    public Collider(DefaultBehaviour gameObject)
    {
        this.gameObject = gameObject;
    }
}
