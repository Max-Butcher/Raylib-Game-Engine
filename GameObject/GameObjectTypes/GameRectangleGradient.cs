using Engine.Physics.ColliderTypes;
using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public abstract class GameRectangleGradient : DefaultBehaviour
{
    public virtual Vector2 size{get; set;} = new(100f, 100f);
    public virtual Color topLeft{get; set;} = Color.White;
    public virtual Color bottomLeft{get; set;} = Color.White;
    public virtual Color topRight{get; set;} = Color.White;
    public virtual Color bottomRight{get; set;} = Color.White;

    /// <summary>
    /// <inheritdoc />
    /// <para>Instantiates a default AABBCollider when using <c>base.Start()</c>, <c>isActive = false</c></para>
    /// </summary>
    protected override void Start()
    {
        colliders = new()
        {
            new AABBCollider(this, size * 0.5f)
        };
    }
}
