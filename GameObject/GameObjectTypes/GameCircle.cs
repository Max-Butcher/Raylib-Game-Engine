using Engine.Physics.ColliderTypes;
using Raylib_cs;

namespace Engine.Objects.ObjectTypes;

public class GameCircle : GameObject
{
    public float radius;
    public Color color;

    public GameCircle(float radius = 0f, Color? color = null)
    {
        this.radius = radius;
        this.color = color ?? Color.White;

        Rigidbody.collider = new CircleCollider();
    }
}
