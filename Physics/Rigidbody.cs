using System.Numerics;
using Engine.Physics.ColliderTypes;

namespace Engine.Physics;

public class Rigidbody
{
    public Collider collider = AABBCollider.Zero;
    public bool usePhysics;
    public bool useGravity;
    public bool isKinematic;
    public float mass;
    public UInt16 includeLayers;
    public Vector3 linearVelocity;
    public float linearDamping;
    public Vector3 angularVelocity;
    public float angularDamping;

    public Rigidbody
    (
        Collider? collider = null, bool usePhysics = false, bool useGravity = false, bool isKinematic = false,
        float mass = 1f, UInt16 includeLayers = 0b0000000000001110, Vector3? linearVelocity = null,
        float linearDamping = 0f, Vector3? angularVelocity = null, float angularDamping = 0f
    )
    {
        this.collider = collider ?? AABBCollider.Zero;
        this.usePhysics = usePhysics;
        this.useGravity = useGravity;
        this.isKinematic = isKinematic;
        this.mass = mass;
        this.includeLayers = includeLayers;
        this.linearVelocity = linearVelocity ?? Vector3.Zero;
        this.linearDamping = linearDamping;
        this.angularVelocity = angularVelocity ?? Vector3.Zero;
        this.angularDamping = angularDamping;
    }

    public Rigidbody()
    {
        collider = AABBCollider.Zero;
        usePhysics = false;
        useGravity = false;
        isKinematic = false;
        mass = 1f;
        includeLayers = 0b0000000000001110;
        linearVelocity = Vector3.Zero;
        linearDamping = 0f;
        angularVelocity = Vector3.Zero;
        angularDamping = 0f;
    }

    public static Rigidbody Default => new();

    public void AddForce()
    {
        
    }

    public void AddTorque()
    {
        
    }

    protected virtual void OnCollisionEnter(){}
    protected virtual void OnCollisionExit(){}
    protected virtual void OnCollisionStay(){}
}
