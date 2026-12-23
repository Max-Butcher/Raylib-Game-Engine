using Engine.Objects;
using Engine.Physics;
using Engine.Rendering;

namespace Engine;

public abstract class DefaultBehaviour
{
    public abstract string name {get; set;}
    public bool isActive
    {
        get;
        set
        {
            if (field == value){return;}
            field = value;
            if (field){OnActive();}
            else{OnDeactive();}
        }
    } = true;

    public virtual Renderer.RenderLayer renderLayer {get; set;}
    public virtual int renderPriority {get; set;}
    public virtual Transform transform
    {
        get;
        set
        {
            field = value;
            transform.gameObject = this;
        }
    }
    public virtual Rigidbody rigidbody
    {
        get;
        set
        {
            field = value;
            rigidbody.gameObject = this;
        }
    }
    public virtual List<Collider> colliders {get; set;}
    

    /// <summary>
    /// List of all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static List<DefaultBehaviour> allDefaultBehaviourObjs = new();

    public DefaultBehaviour()
    {
        transform ??= new(this);
        rigidbody ??= new(this);
        colliders ??= new List<Collider>();
        allDefaultBehaviourObjs.Add(this);
    }

    /// <summary>
    /// Removes the object from being called by <c>DefaultBehaviour</c>
    /// Garbage collector will remove the object from memory if there are no other references to it
    /// </summary>
    public void Destroy()
    {
        isActive = false;
        allDefaultBehaviourObjs.Remove(this);
    }

    /// <summary>
    /// Called when <c>isActive</c> changes from false to true
    /// </summary>
    protected virtual void OnActive(){}

    /// <summary>
    /// Called when <c>isActive</c> changes from true to false
    /// </summary>
    protected virtual void OnDeactive(){}

    /// <summary>
    /// Called at startup
    /// </summary>
    protected virtual void Start(){}

    /// <summary>
    /// Called as often as possible as the main game loop
    /// </summary>
    protected virtual void Update(){}

    /// <summary>
    /// Called <c>fixedUpdateRate</c> times per second
    /// <para><c>fixedUpdateRate</c> Default = 60</para>
    /// </summary>
    protected virtual void FixedUpdate(){}

    /// <summary>
    /// Called after <c>Update()</c> and <c>FixedUpdate()</c>
    /// </summary>
    protected virtual void LateUpdate(){}

    /// <summary>
    /// Called after <c>Update()</c>, <c>FixedUpdate()</c> and <c>LateUpdate()</c> at the same rate as <c>FixedUpdate()</c>
    /// </summary>
    protected virtual void LateFixedUpdate(){}

    /// <summary>
    /// Calls <c>Start()</c> for all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static void StartAll()
    {
        foreach (var obj in allDefaultBehaviourObjs)
        {
            obj.Start();
        }
    }

    /// <summary>
    /// Calls <c>Update()</c> for all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static void UpdateAll()
    {
        foreach (var obj in allDefaultBehaviourObjs)
        {
            obj.Update();
        }
    }

    /// <summary>
    /// Calls <c>FixedUpdate()</c> for all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static void FixedUpdateAll()
    {
        foreach (var obj in allDefaultBehaviourObjs)
        {
            obj.FixedUpdate();
        }
    }

    /// <summary>
    /// Calls <c>LateUpdate()</c> for all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static void LateUpdateAll()
    {
        foreach (var obj in allDefaultBehaviourObjs)
        {
            obj.LateUpdate();
        }
    }

    /// <summary>
    /// Calls <c>LateFixedUpdate()</c> for all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static void LateFixedUpdateAll()
    {
        foreach (var obj in allDefaultBehaviourObjs)
        {
            obj.LateFixedUpdate();
        }
    }
}
