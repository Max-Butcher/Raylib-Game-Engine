using Engine.Objects.ObjectTypes;
using Engine.Physics;
using Engine.Rendering;

public class TestText : GameText
{
    public override string text{get; set;} = "Nope!";
    public override string name {get; set;} = "TestText";
    public override Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.UI;

    protected override void Update()
    {
        List<GameImage> images = allDefaultBehaviourObjs
            .OfType<GameImage>()
            .ToList();
        
        if (images.Count >= 2 &&
            images[0].colliders is { Count: > 0 } colliders0 &&
            images[1].colliders is { Count: > 0 } colliders1)
        {
            Collision collision = Collisions.GetCollision(colliders0[0], colliders1[0]);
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
