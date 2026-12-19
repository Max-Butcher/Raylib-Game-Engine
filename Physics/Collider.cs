namespace Engine.Physics;

public abstract class Collider
{
    public abstract ColliderType colliderType{get; set;}
}

public enum ColliderType
{
    AABB = 0,
    Circle = 1,
    OBB = 2
}