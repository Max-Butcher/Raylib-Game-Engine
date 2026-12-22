using Engine.Physics.ColliderTypes;
using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public abstract class GameRectangleGradient : DefaultBehaviour
{
    public virtual Vector2 size{get; set;}
    public virtual Color topLeft{get; set;}
    public virtual Color bottomLeft{get; set;}
    public virtual Color topRight{get; set;}
    public virtual Color bottomRight{get; set;}

    protected GameRectangleGradient()
    {
        colliders ??= new([new AABBCollider(this, size / 2f)]);
    }
}
