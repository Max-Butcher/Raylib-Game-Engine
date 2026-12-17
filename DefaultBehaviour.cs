using System;

namespace Engine;

public abstract class DefaultBehaviour
{
    /// <summary>
    /// List of all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static List<DefaultBehaviour> allDefaultBehaviourObjs = new();

    public DefaultBehaviour()
    {
        allDefaultBehaviourObjs.Add(this);
    }

    public void Destroy()
    {
        allDefaultBehaviourObjs.Remove(this);
    }

    /// <summary>
    /// Called at startup
    /// </summary>
    public virtual void Start(){}

    /// <summary>
    /// Called as often as possible as the main game loop
    /// </summary>
    public virtual void Update(){}

    /// <summary>
    /// Called <c>fixedUpdateRate</c> times per second
    /// <para><c>fixedUpdateRate</c> Default = 60</para>
    /// </summary>
    public virtual void FixedUpdate(){}

    /// <summary>
    /// Called after <c>Update()</c> and <c>FixedUpdate()</c>
    /// </summary>
    public virtual void LateUpdate(){}

    /// <summary>
    /// Called after <c>Update()</c>, <c>FixedUpdate()</c> and <c>LateUpdate()</c> at the same rate as <c>FixedUpdate()</c>
    /// </summary>
    public virtual void LateFixedUpdate(){}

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
