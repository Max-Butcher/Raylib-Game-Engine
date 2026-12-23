using System.Net.Http.Headers;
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
    public static Collision GetCollision(Collider collider1, Collider collider2)
    {
        if (collider1 is null || collider2 is null || !collider1.isActive || !collider2.isActive)
        {
            return Collision.None;
        }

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
        float distance = (collider1.centre - collider2.centre).Length();
        float radiusSum = collider1.radius + collider2.radius;
        if (distance > radiusSum)
        {
            return Collision.None;
        }

        Vector2 collisionNormal = Vector2.Normalize(collider2.centre - collider1.centre);

        float magnitude = radiusSum - distance;

        return new(true, collisionNormal, magnitude);
    }

    private static Collision GetCollisionAabbAabb(AABBCollider collider1, AABBCollider collider2)
    {
        float distance = (collider1.centre - collider2.centre).Length();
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
            float distanceY = collider1.centre.Y - collider2.centre.Y;
            Vector2 collisionNormal = distanceY >= 0f ? Vector2.UnitY : -Vector2.UnitY;
            return new(true, collisionNormal, magnitudeY);
        }
        else
        {
            float distanceX = collider1.centre.X - collider2.centre.X;
            Vector2 collisionNormal = distanceX >= 0f ? Vector2.UnitX : -Vector2.UnitX;
            return new(true, collisionNormal, magnitudeX);
        }
    }

    private static Collision GetCollisionObbObb(OBBCollider collider1, OBBCollider collider2)
    {
        GetAxesOBB(collider1, out Vector2 c1X, out Vector2 c1Y);
        GetAxesOBB(collider2, out Vector2 c2X, out Vector2 c2Y);

        Vector2 diff = collider2.centre - collider1.centre;

        float magnitude = float.PositiveInfinity;
        Vector2 collisionNormal = Vector2.Zero;

        if (!TestObbObbAxis(c1X, diff, collider1, c1X, c1Y, collider2, c2X, c2Y, ref magnitude, ref collisionNormal))
        {
            return Collision.None;
        }
        if (!TestObbObbAxis(c1Y, diff, collider1, c1X, c1Y, collider2, c2X, c2Y, ref magnitude, ref collisionNormal))
        {
            return Collision.None;
        }

        if (!TestObbObbAxis(c2X, diff, collider1, c1X, c1Y, collider2, c2X, c2Y, ref magnitude, ref collisionNormal))
        {
            return Collision.None;
        }
        if (!TestObbObbAxis(c2Y, diff, collider1, c1X, c1Y, collider2, c2X, c2Y, ref magnitude, ref collisionNormal))
        {
            return Collision.None;
        }

        if (Vector2.Dot(diff, collisionNormal) > 0f)
        {
            collisionNormal = -collisionNormal;
        }

        return new Collision(true, collisionNormal, magnitude);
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
        float left = c.centre.X - c.halfSize.X;
        float right = c.centre.X + c.halfSize.X;
        float bottom = c.centre.Y - c.halfSize.Y;
        float top = c.centre.Y + c.halfSize.Y;

        return new(left, right, bottom, top);
    }

    private static void GetAxesOBB(OBBCollider c, out Vector2 right, out Vector2 up)
    {
        float cos = MathF.Cos(float.DegreesToRadians(c.gameObject.transform.rotation));
        float sin = MathF.Sin(float.DegreesToRadians(c.gameObject.transform.rotation));
        right = new(cos, sin);
        up = new(-sin, cos);
    }

    public static bool TestObbObbAxis
    (
        Vector2 axis, Vector2 diff,
        OBBCollider c1, Vector2 c1AxisX, Vector2 c1AxisY,
        OBBCollider c2, Vector2 c2AxisX, Vector2 c2AxisY,
        ref float magnitude, ref Vector2 smallestAxis
    )
    {
        float distance = MathF.Abs(Vector2.Dot(diff, axis));

        float c1Radius =
            c1.halfSize.X * MathF.Abs(Vector2.Dot(c1AxisX, axis)) +
            c1.halfSize.Y * MathF.Abs(Vector2.Dot(c1AxisY, axis));

        float c2Radius =
            c2.halfSize.X * MathF.Abs(Vector2.Dot(c2AxisX, axis)) +
            c2.halfSize.Y * MathF.Abs(Vector2.Dot(c2AxisY, axis));

        float overlap = (c1Radius + c2Radius) - distance;

        if (overlap < 0f)
        {
            return false;
        }

        if (overlap < magnitude)
        {
            magnitude = overlap;
            smallestAxis = axis;
        }

        return true;
    }
}
