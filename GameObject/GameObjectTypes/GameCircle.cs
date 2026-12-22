using Engine.Physics;
using Engine.Physics.ColliderTypes;
using Raylib_cs;

namespace Engine.Objects.ObjectTypes;

public abstract class GameCircle : DefaultBehaviour
{
    public virtual float radius{get; set;} = 100f;
    public virtual Color color{get; set;} = Color.White;

    protected GameCircle()
    {
        colliders ??= new([new CircleCollider(this, radius)]);
    }
}
