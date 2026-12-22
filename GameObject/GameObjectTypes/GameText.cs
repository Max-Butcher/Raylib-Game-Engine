using Engine.Physics.ColliderTypes;

namespace Engine.Objects.ObjectTypes;

public abstract class GameText : DefaultBehaviour
{
    public virtual string text{get; set;}
    public virtual float fontSize{get; set;}
    public virtual Raylib_cs.Font font{get; set;}
    public virtual float spacing{get; set;}
    public virtual Raylib_cs.Color color{get; set;}

    private GameText()
    {
        text ??= "";
        colliders ??= new([new AABBCollider(this, Raylib_cs.Raylib.MeasureTextEx(font, text, fontSize, spacing))]);
    }
}