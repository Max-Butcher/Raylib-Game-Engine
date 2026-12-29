using Engine.Objects.ObjectTypes;
using Engine.Physics;
using Engine.Rendering;

public class TestText : GameText
{
    public override string text{get; set;} = "Nope!";
    public override string name {get; set;} = "TestText";
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.UI;

    private Collider? c1;
    private Collider? c2;
    protected override void Start()
    {
        base.Start();
        c1 = GetGameObject("TestCircle")?.colliders[0];
        c2 = GetGameObject("TestRectangle")?.colliders[0];
    }

    protected override void Update()
    {       
        if (allGameCircles.Count > 0 && allGameRectangles.Count > 0)
        {
            Collision collision = Collisions.GetCollision(c1, c2);
            if (collision.didCollide)
            {
                text = "Did Collide";
            }
            else
            {
                text = "Did Not Collide";
            }
        }
    }
}
