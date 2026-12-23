using Engine;
using Engine.Objects.ObjectTypes;
using Engine.Physics;
using Engine.Rendering;
using Raylib_cs;

public class TestText : GameText
{
    public override string text{get; set;} = "Nope!";
    public override string name {get; set;} = "TestText";
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.UI;

    protected override void Update()
    {       
        if (allGameCircles.Count > 0 && allGameRectangles.Count > 0)
        {
            Collider c1 = allGameCircles[0].colliders[0];
            Collider c2 = allGameRectangles[0].colliders[0];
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
