using Engine.Objects;
using Engine.Objects.ObjectTypes;
using Engine.Rendering;

public class TestCircle : GameCircle
{
    public override string name {get; set;} = "TestCircle";
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.Default;
    public override Transform transform {get; set;}

    public TestCircle()
    {
        transform = new(this, new(100f, 200f));
        isActive = false;
    }
}
