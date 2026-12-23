using Engine.Physics.ColliderTypes;
using Raylib_cs;
using System.Numerics;

namespace Engine.Objects.ObjectTypes;

public abstract class GameText : DefaultBehaviour
{
    public virtual string text{get; set;} = "";
    public virtual float fontSize{get; set;} = 36f;
    public virtual Font font{get; set;} = Raylib.GetFontDefault();
    public virtual float spacing{get; set;} = 2f;
    public virtual Color color{get; set;} = Color.White;

    /// <summary>
    /// <inheritdoc />
    /// <para>Instantiates a default AABBCollider when using <c>base.Start()</c>, <c>isActive = false</c></para>
    /// </summary>
    protected override void Start()
    {
        Vector2 textSize = Raylib.MeasureTextEx(font, text, fontSize, spacing);
        colliders = new()
        {
            new AABBCollider(this, textSize * 0.5f)
        };
    }
}