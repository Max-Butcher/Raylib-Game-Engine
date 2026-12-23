using Engine.Physics.ColliderTypes;
using Raylib_cs;

namespace Engine.Objects.ObjectTypes;

public abstract class GameCircle : DefaultBehaviour
{
    public virtual float radius{get; set;} = 100f;
    public virtual Color color{get; set;} = Color.White;

    /// <summary>
    /// <inheritdoc />
    /// <para>Instantiates a default CircleCollider when using <c>base.Start()</c>, <c>isActive = false</c></para>
    /// </summary>
    protected override void Start()
    {
        colliders = new()
        {
            new CircleCollider(this, radius)
        };
    }
}
