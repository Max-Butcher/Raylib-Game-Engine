using Engine.Physics.ColliderTypes;
using Raylib_cs;

namespace Engine.Objects.ObjectTypes;

public abstract class GameImage : DefaultBehaviour
{
    public virtual Texture2D image{get; set;}
    public virtual Color tint{get; set;}

    protected GameImage()
    {
        colliders ??= new([new OBBCollider(this, image.Dimensions * transform.scale)]);
    }
}