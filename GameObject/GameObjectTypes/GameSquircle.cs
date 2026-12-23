using Engine.Physics.ColliderTypes;
using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public abstract class GameSquircle : DefaultBehaviour
{
    public virtual Vector2 size{get; set;} = new(100f, 100f);
    public virtual float roundness{get; set;}  = 1f;
    public virtual int segments{get; set;} = 1;
    public virtual Color color{get; set;} = Color.White;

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
