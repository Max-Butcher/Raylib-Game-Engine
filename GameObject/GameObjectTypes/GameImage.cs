using Engine.Physics.ColliderTypes;
using Raylib_cs;

namespace Engine.Objects.ObjectTypes;

public abstract class GameImage : DefaultBehaviour
{
    public abstract Texture2D image{get; set;}
    public virtual Color tint{get; set;} = Color.White;

    /// <summary>
    /// <inheritdoc />
    /// <para>Instantiates a default OBBCollider when using <c>base.Start()</c>, <c>isActive = false</c></para>
    /// </summary>
    protected override void Start()
    {
        colliders = new()
        {
            new OBBCollider(this, image.Dimensions * transform.scale * 0.5f)
        };
    }
}