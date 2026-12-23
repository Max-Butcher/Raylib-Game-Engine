using System.Numerics;
using Engine.Objects.ObjectTypes;
using Raylib_cs;

public class TestRectangle : GameRectangle
{
    public override string name {get; set;} = "TestRectangle";
    public override int renderPriority {get; set;} = 1;
    public override Vector2 size {get; set;} = new(400f, 300f);
    public override Color color {get; set;} = new(1f, 1f, 0f, 0.5f);

    public TestRectangle()
    {
        transform = new(this, new(-200f, 300f));
    }

    protected override void Start()
    {
        base.Start();
        colliders[0]?.isActive = true;
    }
}
