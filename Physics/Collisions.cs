using System.Numerics;
using Engine.Physics.ColliderTypes;

namespace Engine.Physics;

public struct Collision
{
    public bool didCollide{get;} = false;
    public Vector2 normal{get; private set;} = Vector2.Zero;
    public float magnitude{get;} = 0f;

    public Collision(bool didCollide, Vector2 normal, float magnitude)
    {
        this.didCollide = didCollide;
        this.normal = normal;
        this.magnitude = magnitude;
    }

    public Collision()
    {
        didCollide = false;
        normal = Vector2.Zero;
        magnitude = 0f;
    }

    public static Collision None = new();
}

public static class Collisions
{
    /// <summary>
    /// Treats the collision as <c>collider1</c> hitting <c>collider2</c>, the resulting normal will point towards <c>collider1</c>
    /// </summary>
    /// <returns><c>Collision</c></returns>
    public static Collision GetCollision(object collider1, object collider2)
    {
        switch (collider1, collider2)
        {
            case (CircleCollider c1, CircleCollider c2):
                return GetCollisionCircleCircle(c1, c2);
            case (AABBCollider c1, AABBCollider c2):
                return GetCollisionAabbAabb(c1, c2);
            case (OBBCollider c1, OBBCollider c2):
                return GetCollisionObbObb(c1, c2);
            case (CircleCollider c1, AABBCollider c2):
                return GetCollisionCircleAabb(c1, c2);
            case (AABBCollider c1, CircleCollider c2):
                return GetCollisionAabbCircle(c1, c2);
            case (CircleCollider c1, OBBCollider c2):
                return GetCollisionCircleObb(c1,c2);
            case (OBBCollider c1, CircleCollider c2):
                return GetCollisionObbCircle(c1,c2);
            case (AABBCollider c1, OBBCollider c2):
                return GetCollisionAabbObb(c1,c2);
            case (OBBCollider c1, AABBCollider c2):
                return GetCollisionObbAabb(c1,c2);
            default:
                return Collision.None;
        }
    }

    private static Collision GetCollisionCircleCircle(CircleCollider collider1, CircleCollider collider2)
    {
        float distance = (collider1.pos - collider2.pos).Length();
        float radiusSum = collider1.radius + collider2.radius;
        if (distance > radiusSum)
        {
            return Collision.None;
        }

        Vector2 collisionNormal = Vector2.Normalize(collider2.pos - collider1.pos);

        float magnitude = radiusSum - distance;

        return new(true, collisionNormal, magnitude);
    }

    private static Collision GetCollisionAabbAabb(AABBCollider collider1, AABBCollider collider2)
    {
        float distance = (collider1.pos - collider2.pos).Length();
        Box c1 = AABBSides(collider1);
        Box c2 = AABBSides(collider2);

        if (!(c1.left <= c2.right && c1.right >= c2.left && c1.bottom <= c2.top && c1.top >= c2.bottom))
        {
            return Collision.None;
        }
        
        float magnitudeX = MathF.Min(c1.right, c2.right) - MathF.Max(c1.left, c2.left);
        float magnitudeY = MathF.Min(c1.top, c2.top) - MathF.Max(c1.bottom, c2.bottom);

        if (magnitudeY >= magnitudeX)
        {
            float distanceY = collider1.pos.Y - collider2.pos.Y;
            Vector2 collisionNormal = distanceY >= 0f ? Vector2.UnitY : -Vector2.UnitY;
            return new(true, collisionNormal, magnitudeY);
        }
        else
        {
            float distanceX = collider1.pos.X - collider2.pos.X;
            Vector2 collisionNormal = distanceX >= 0f ? Vector2.UnitX : -Vector2.UnitX;
            return new(true, collisionNormal, magnitudeY);
        }
    }

    private static Collision GetCollisionObbObb(OBBCollider collider1, OBBCollider collider2)
    {
        return Collision.None;
    }

    private static Collision GetCollisionCircleAabb(CircleCollider collider1, AABBCollider collider2)
    {
        return Collision.None;
    }

    private static Collision GetCollisionAabbCircle(AABBCollider collider1, CircleCollider collider2)
    {
        return Collision.None;
    }

    private static Collision GetCollisionCircleObb(CircleCollider collider1, OBBCollider collider2)
    {
        return Collision.None;
    }

    private static Collision GetCollisionObbCircle(OBBCollider collider1, CircleCollider collider2)
    {
        return Collision.None;
    }

    private static Collision GetCollisionAabbObb(AABBCollider collider1, OBBCollider collider2)
    {
        return Collision.None;
    }

    private static Collision GetCollisionObbAabb(OBBCollider collider1, AABBCollider collider2)
    {
        return Collision.None;
    }

    private struct Box
    {
        public float left, right, bottom, top;

        public Box()
        {
            left = 0f;
            right = 0f;
            bottom = 0f;
            top = 0f;
        }

        public Box(float left, float right, float bottom, float top)
        {
            this.left = left;
            this.right = right;
            this.bottom = bottom;
            this.top = top;
        }
    }

    private static Box AABBSides(AABBCollider c)
    {
        float left = c.pos.X - c.halfSize.X;
        float right = c.pos.X + c.halfSize.X;
        float bottom = c.pos.Y - c.halfSize.Y;
        float top = c.pos.Y + c.halfSize.Y;

        return new(left, right, bottom, top);
    }
}
