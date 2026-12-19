using System.Numerics;
using Engine.Physics.ColliderTypes;

namespace Engine.Physics;

public class Collision
{
    public bool didCollide{get;} = false;
    public Vector2 normal{get;} = Vector2.Zero;
    public Vector2[] collisionPair{get;} = [];
    public float magnitude{get;} = 0f;

    public Collision(bool didCollide, Vector2 normal, Vector2[] collisionPair, float magnitude)
    {
        this.didCollide = didCollide;
        this.normal = normal;
        this.collisionPair = collisionPair;
        this.magnitude = magnitude;
    }

    public Collision()
    {
        didCollide = false;
        normal = Vector2.Zero;
        Vector2[] collisionPair = [];
        magnitude = 0f;
    }

    public static Collision None = new();
}

public static class Collisions
{
    public static Collision GetCollision(CircleCollider collider1, CircleCollider collider2, bool swapColliderOrder = false)
    {
        if (swapColliderOrder)
        {
            (collider1, collider2) = (collider2, collider1);
        }

        float distance = (collider1.centre - collider2.centre).Length();
        float radiusSum = collider1.radius + collider2.radius;
        if (distance > radiusSum)
        {
            return Collision.None;
        }

        Vector2[] collisionPair = new Vector2[2];
        if (distance != 0f && distance > MathF.Abs(collider1.radius - collider2.radius))
        {
            float a = ((collider1.radius * collider1.radius) - (collider2.radius * collider2.radius) + (distance * distance)) / (distance * 2f);
            float h = MathF.Sqrt((collider1.radius * collider1.radius) - (a * a));

            Vector2 c = new(
                (collider1.centre.X + (a * (collider2.centre.X - collider1.centre.X))) / distance,
                (collider1.centre.Y + (a * (collider2.centre.Y - collider1.centre.Y))) / distance);

            collisionPair[0] = new(
                c.X + h * (collider2.centre.Y - collider1.centre.Y) / distance,
                c.Y - h * (collider2.centre.Y - collider1.centre.Y) / distance
            );

            collisionPair[1] = new(
                c.X - h * (collider2.centre.Y - collider1.centre.Y) / distance,
                c.Y + h * (collider2.centre.Y - collider1.centre.Y) / distance
            );
        }

        Vector2 collisionNormal = Vector2.Zero;
        float magnitude = radiusSum - distance;

        return new Collision(true, collisionNormal, collisionPair, magnitude);
    }

    public static Collision GetCollision(AABBCollider collider1, AABBCollider collider2, bool swapColliderOrder = false)
    {
        if (swapColliderOrder)
        {
            (collider1, collider2) = (collider2, collider1);
        }

        return Collision.None;
    }

    public static Collision GetCollision(OBBCollider collider1, OBBCollider collider2, bool swapColliderOrder = false)
    {
        if (swapColliderOrder)
        {
            (collider1, collider2) = (collider2, collider1);
        }

        return Collision.None;
    }

    public static Collision GetCollision(CircleCollider circleCollider, AABBCollider aabbCollider, bool swapColliderOrder = false)
    {
        return Collision.None;
    }

    public static Collision GetCollision(CircleCollider circleCollider, OBBCollider obbCollider, bool swapColliderOrder = false)
    {
        return Collision.None;
    }

    public static Collision GetCollision(AABBCollider aabbCollider, OBBCollider obbCollider, bool swapColliderOrder = false)
    {
        return Collision.None;
    }
}
