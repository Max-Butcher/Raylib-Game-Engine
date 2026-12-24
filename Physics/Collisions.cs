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

    public static readonly Collision None = new();
}

public static class Collisions
{
    /// <summary>
    /// Treats the collision as <c>collider1</c> hitting <c>collider2</c>, the resulting normal will point towards <c>collider1</c>
    /// </summary>
    /// <returns><c>Collision</c></returns>
    public static Collision GetCollision(Collider? collider1, Collider? collider2)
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
                return GetCollisionCircleAabb(c2, c1, true);
            case (CircleCollider c1, OBBCollider c2):
                return GetCollisionCircleObb(c1,c2);
            case (OBBCollider c1, CircleCollider c2):
                return GetCollisionCircleObb(c2,c1, true);
            case (AABBCollider c1, OBBCollider c2):
                return GetCollisionAabbObb(c1,c2);
            case (OBBCollider c1, AABBCollider c2):
                return GetCollisionAabbObb(c2,c1, true);
            default:
                return Collision.None;
        }
    }

    private static Collision GetCollisionCircleCircle(CircleCollider collider1, CircleCollider collider2)
    {
        Vector2 diff = collider1.centre - collider2.centre;
        float distance = diff.LengthSquared();
        float radiusSum = collider1.radius + collider2.radius;
        if (distance > radiusSum * radiusSum)
        {
            return Collision.None;
        }

        distance = MathF.Sqrt(distance);

        Vector2 collisionNormal = distance > 1e-5f ? diff / distance : Vector2.UnitY;

        float magnitude = radiusSum - distance;

        return new(true, collisionNormal, magnitude);
    }

    private static Collision GetCollisionAabbAabb(AABBCollider collider1, AABBCollider collider2)
    {
        Box c1 = AABBSides(collider1);
        Box c2 = AABBSides(collider2);

        if (!(c1.left <= c2.right && c1.right >= c2.left && c1.bottom <= c2.top && c1.top >= c2.bottom))
        {
            return Collision.None;
        }
        
        float magnitudeX = MathF.Min(c1.right, c2.right) - MathF.Max(c1.left, c2.left);
        float magnitudeY = MathF.Min(c1.top, c2.top) - MathF.Max(c1.bottom, c2.bottom);

        if (magnitudeY < magnitudeX)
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

        ReadOnlySpan<Vector2> axes = [c1X, c1Y, c2X, c2Y];

        foreach (Vector2 axis in axes)
        {
            float distance = MathF.Abs(Vector2.Dot(diff, axis));

            float c1Radius =
                collider1.halfSize.X * MathF.Abs(Vector2.Dot(c1X, axis)) +
                collider1.halfSize.Y * MathF.Abs(Vector2.Dot(c1Y, axis));

            float c2Radius =
                collider2.halfSize.X * MathF.Abs(Vector2.Dot(c2X, axis)) +
                collider2.halfSize.Y * MathF.Abs(Vector2.Dot(c2Y, axis));

            float overlap = c1Radius + c2Radius - distance;

            if (overlap < 0f)
            {
                return Collision.None;
            }

            if (overlap < magnitude)
            {
                magnitude = overlap;
                collisionNormal = axis;
            }
        }

        if (Vector2.Dot(diff, collisionNormal) > 0f)
        {
            collisionNormal = -collisionNormal;
        }

        return new Collision(true, collisionNormal, magnitude);
    }

    private static Collision GetCollisionCircleAabb(CircleCollider collider1, AABBCollider collider2, bool reverseOrder = false)
    {
        Vector2 circleCentre = collider1.centre;
        Vector2 aabbCentre = collider2.centre;
        Box aabbSides = AABBSides(collider2);

        Vector2 aabbClosestPoint = new(
            Math.Clamp(circleCentre.X, aabbSides.left, aabbSides.right),
            Math.Clamp(circleCentre.Y, aabbSides.bottom, aabbSides.top)
        );

        Vector2 diff = collider1.centre - aabbClosestPoint;
        float distSq = diff.LengthSquared();

        if (distSq > collider1.radius * collider1.radius)
        {
            return Collision.None;
        }

        Vector2 collisionNormal;
        float magnitude;

        if (distSq > 0)
        {
            float dist = MathF.Sqrt(distSq);
            collisionNormal = diff / dist;
            magnitude = collider1.radius - dist;
        }
        else
        {
            float magnitudeX = collider2.halfSize.X - MathF.Abs(circleCentre.X - aabbCentre.X);
            float magnitudeY = collider2.halfSize.Y - MathF.Abs(circleCentre.Y - aabbCentre.Y);

            if (magnitudeY < magnitudeX)
            {
                float dirY = (circleCentre.Y - aabbCentre.Y) >= 0f ? 1f : -1f;
                collisionNormal = new(0f, dirY);
                magnitude = magnitudeY;
            }
            else
            {
                float dirX = (circleCentre.X - aabbCentre.X) >= 0f ? 1f : -1f;
                collisionNormal = new(dirX, 0f);
                magnitude = magnitudeX;
            }
        }

        if (reverseOrder)
        {
            collisionNormal = -collisionNormal;
        }

        return new(true, collisionNormal, magnitude);
    }

    private static Collision GetCollisionCircleObb(CircleCollider collider1, OBBCollider collider2, bool reverseOrder = false)
    {
        GetAxesOBB(collider2, out Vector2 right, out Vector2 up);
        Vector2 diff = collider1.centre - collider2.centre;
        Vector2 localCircle = new(Vector2.Dot(diff, right), Vector2.Dot(diff, up));

        Vector2 obbClosestPoint = new(
            Math.Clamp(localCircle.X, -collider2.halfSize.X, collider2.halfSize.X),
            Math.Clamp(localCircle.Y, -collider2.halfSize.Y, collider2.halfSize.Y)
        );

        Vector2 localDiff = localCircle - obbClosestPoint;
        float distSq = localDiff.LengthSquared();

        if (distSq > collider1.radius * collider1.radius)
        {
            return Collision.None;
        }

        Vector2 localNormal;
        float magnitude;

        if (distSq > 0f)
        {
            float dist = MathF.Sqrt(distSq);
            localNormal = localDiff / dist;
            magnitude = collider1.radius - dist;
        }
        else
        {
            float magnitudeX = collider2.halfSize.X - MathF.Abs(localCircle.X);
            float magnitudeY = collider2.halfSize.Y - MathF.Abs(localCircle.Y);

            if (magnitudeY < magnitudeX)
            {
                float dirY = localCircle.Y >= 0f ? 1f : -1f;
                localNormal = new(0f, dirY);
                magnitude = magnitudeY;
            }
            else
            {
                float dirX = localCircle.X >= 0f ? 1f : -1f;
                localNormal = new(dirX, 0f);
                magnitude = magnitudeX;
            }
        }

        Vector2 collisionNormal = (right * localNormal.X) + (up * localNormal.Y);

        if (reverseOrder)
        {
            collisionNormal = -collisionNormal;
        }

        return new(true, collisionNormal, magnitude);
    }

    private static Collision GetCollisionAabbObb(AABBCollider collider1, OBBCollider collider2, bool reverseOrder = false)
    {
        Vector2 diff = collider2.centre - collider1.centre;

        Vector2 aabbX = Vector2.UnitX;
        Vector2 aabbY = Vector2.UnitY;

        GetAxesOBB(collider2, out Vector2 obbX, out Vector2 obbY);

        ReadOnlySpan<Vector2> axes = [aabbX, aabbY, obbX, obbY];

        float magnitude = float.PositiveInfinity;
        Vector2 collisionNormal = Vector2.Zero;

        foreach (Vector2 axis in axes)
        {
            float distance = MathF.Abs(Vector2.Dot(diff, axis));

            float aabbRadius =
                collider1.halfSize.X * MathF.Abs(Vector2.Dot(aabbX, axis)) +
                collider1.halfSize.Y * MathF.Abs(Vector2.Dot(aabbY, axis));

            float obbRadius =
                collider2.halfSize.X * MathF.Abs(Vector2.Dot(obbX, axis)) +
                collider2.halfSize.Y * MathF.Abs(Vector2.Dot(obbY, axis));

            float overlap = aabbRadius + obbRadius - distance;

            if (overlap < 0f)
            {
                return Collision.None;
            }

            if (overlap < magnitude)
            {
                magnitude = overlap;
                collisionNormal = axis;
            }
        }

        if (Vector2.Dot(diff, collisionNormal) > 0f)
        {
            collisionNormal = -collisionNormal;
        }

        if (reverseOrder)
        {
            collisionNormal = -collisionNormal;
        }

        return new(true, collisionNormal, magnitude);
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
}
