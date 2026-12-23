using System.Numerics;
using Engine.Objects.ObjectTypes;
using Raylib_cs;
using Engine.Rendering;

public class Background : GameRectangleGradient
{
    public override string name {get; set;} = "Background";
    public override Vector2 size {get; set;} = new(1920f, 1080f);
    public override Color topLeft {get; set;} = Color.Red;
    public override Color bottomLeft {get; set;} = Color.Yellow;
    public override Color topRight {get; set;} = Color.Green;
    public override Color bottomRight{get; set;} = Color.Blue;
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.Background;
}
