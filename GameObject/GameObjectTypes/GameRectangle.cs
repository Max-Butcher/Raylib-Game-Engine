using Engine.Physics.ColliderTypes;
using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public abstract  class GameRectangle : DefaultBehaviour
{
    public virtual Vector2 size{get; set;}
    public virtual Color color{get; set;}

    protected GameRectangle()
    {
        colliders ??= new([new AABBCollider(this, size / 2f)]);
    }
}
