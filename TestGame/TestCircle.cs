using Engine.Objects.ObjectTypes;
using Raylib_cs;

public class TestCircle : GameCircle
{
    public override string name {get; set;} = "TestCircle";
    public override Color color {get; set;} = new(0f, 1f, 1f, 0.5f);

    public TestCircle()
    {
        transform = new(this, new(50f, 200f));
        isActive = true;
    }

    protected override void Start()
    {
        base.Start();
        colliders[0]?.isActive = true;
    }
}
