using Engine;
using Engine.Objects.ObjectTypes;
using Engine.Rendering;
using Raylib_cs;

public class TestImage1 : GameImage
{
    public override string name {get; set;} = "TestImage1";
    public override Texture2D image {get; set;}
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.Default;
    public override int renderPriority {get; set;} = 0;
    public override Engine.Objects.Transform transform {get; set;}
    public override Color tint {get; set;} = new(1f, 1f, 1f, 0.5f);

    public TestImage1()
    {
        transform = new(this, new(100f, 200f), 20f, 0.1f);
        image = Raylib.LoadTexture(Assets.GetAssetFilePath("Assets/WhiteBlueGrid.png"));
    }

    protected override void Start()
    {
        base.Start();
        colliders[0]?.isActive = true;
    }
}
