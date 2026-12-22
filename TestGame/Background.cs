using System.Numerics;

public class Background : GameRectangleGradient
{
    public override Vector2 size {get; set;} = new(1920f, 1080f);
    public override Color topLeft {get; set;} = Color.Red;
    public override Color bottomLeft {get; set;} = Color.Yellow;
    public override Color topRight {get; set;} = Color.Green;
    public override Color bottomRight{get; set;} = Color.Blue;
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.Background;
}
