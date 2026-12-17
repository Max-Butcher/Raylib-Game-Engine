namespace Engine;

public class GameObject : DefaultBehaviour
{
    public bool isActive = true;
    public Renderer.RenderLayer renderLayer = Renderer.RenderLayer.Default;
    public Transform Transform = Transform.Default;

    public GameObject()
    {
        Transform = new Transform();
    }
}
