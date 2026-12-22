using Engine.Physics.ColliderTypes;
using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public abstract class GameSquircle : DefaultBehaviour
{
    public virtual Vector2 size{get; set;}
    public virtual float roundness{get; set;}
    public virtual int segments{get; set;}
    public virtual Color color{get; set;}

    protected GameSquircle()
    {
        colliders ??= new([new AABBCollider(this, size / 2f)]);
    }
}
