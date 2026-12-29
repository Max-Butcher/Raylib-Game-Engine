using System.Numerics;

namespace Engine.Objects;

public class Transform
{
    public DefaultBehaviour gameObject;
    public Vector2 position;
    public float rotation
    {
        get;
        set
        {
            // Clamps rotation 0-360
            float r = value % 360f;
            field = r < 0f ? r + 360f : r;
        }
    }
    public float scale;
    public DefaultBehaviour? parent;

    public Vector2 right
    {
        get
        {
            float angle = float.DegreesToRadians(rotation);
            return new(MathF.Cos(angle), MathF.Sin(angle));
        }
    }
    public Vector2 up => new(-right.Y, right.X);

    public Vector2 localPosition
    {
        get
        {
            if (parent == null)
            {
                return position;
            }

            Vector2 offset = position - parent.transform.position;
            return new(Vector2.Dot(offset, parent.transform.right), Vector2.Dot(offset, parent.transform.up));
        }
        set
        {
            if (parent is null)
            {
                position = value;
                return;
            }

            position = parent!.transform.position + value.X * parent.transform.right + value.Y * parent.transform.up;
        }
    }
    public float localRotation
    {
        get => parent is null ? rotation : rotation - parent.transform.rotation;
        set
        {
            if (parent is null)
            {
                rotation = value;
                return;
            }

            rotation = value + parent!.transform.rotation;
        }
    }
    public float localScale
    {
        get => parent is null ? scale : scale / parent.transform.scale;
        set
        {
            if (parent is null)
            {
                scale = value;
                return;
            }

            scale = value * parent!.transform.scale;
        }
    }

    public Transform
    (
        DefaultBehaviour gameObject,
        Vector2? localPosition = null, float? localRotation = null, float? localScale = null,
        DefaultBehaviour? parent = null
    )
    {
        this.gameObject = gameObject;
        this.parent = parent;
        this.localPosition = localPosition ?? Vector2.Zero;
        this.localRotation = localRotation ?? 0f;
        this.localScale = localScale ?? 1f;
    }
}
