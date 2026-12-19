using Engine.Physics;
using Engine.Rendering;

namespace Engine.Objects;

public class GameObject : DefaultBehaviour
{
    public bool isActive
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }
            field = value;
            if (field)
            {
                OnActive();
            }
            else
            {
                OnDeactive();
            }
        }
    } = true;
    
    public Renderer.RenderLayer renderLayer = Renderer.RenderLayer.Default;
    public Transform Transform = Transform.Default;
    public Rigidbody Rigidbody = Rigidbody.Default;

    public GameObject()
    {
        Transform = new Transform();
    }

    public virtual void OnActive(){}

    public virtual void OnDeactive(){}
}
