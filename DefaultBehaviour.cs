using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Engine.Objects;
using Engine.Objects.ObjectTypes;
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

    public virtual Renderer.RenderLayer renderLayer {get; set;} = Renderer.RenderLayer.Default;
    public virtual int renderPriority {get; set;} = 0;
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


    #region Static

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

    /// <summary>
    /// List of all active objects using <c>DefaultBehaviour</c>
    /// </summary>
    public static readonly ObservableCollection<DefaultBehaviour> allDefaultBehaviourObjs = new();

    /// <summary>
    /// Adds a listener to <c>allDefaultBehaviourObjs</c> to update game object lists when changed
    /// </summary>
    public static void InitCollection()
    {
        allDefaultBehaviourObjs.CollectionChanged -= OnCollectionChanged;
        allDefaultBehaviourObjs.CollectionChanged += OnCollectionChanged;
        RefreshLists();
    }

    private static void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => RefreshLists();

    private static void RefreshLists()
    {
        allGameCircles = GetDefaultBehavioursOfType<GameCircle>();
        allGameImages = GetDefaultBehavioursOfType<GameImage>();
        allGameRectangles = GetDefaultBehavioursOfType<GameRectangle>();
        allGameRectangleGradients = GetDefaultBehavioursOfType<GameRectangleGradient>();
        allGameSquircles = GetDefaultBehavioursOfType<GameSquircle>();
        allGameTexts = GetDefaultBehavioursOfType<GameText>();
    }

    public static IReadOnlyList<GameCircle> allGameCircles {get; private set;} = new List<GameCircle>();
    public static IReadOnlyList<GameImage> allGameImages = new List<GameImage>();
    public static IReadOnlyList<GameRectangle> allGameRectangles = new List<GameRectangle>();
    public static IReadOnlyList<GameRectangleGradient> allGameRectangleGradients = new List<GameRectangleGradient>();
    public static IReadOnlyList<GameSquircle> allGameSquircles = new List<GameSquircle>();
    public static IReadOnlyList<GameText> allGameTexts = new List<GameText>();

    /// <summary>
    /// Returns all instances of type <c>T</c> in <c>allDefaultBehaviourObjs</c>
    /// </summary>
    public static List<T> GetDefaultBehavioursOfType<T>()
        where T : DefaultBehaviour => allDefaultBehaviourObjs.OfType<T>().ToList();

    public static DefaultBehaviour? GetGameObject(string name)
    {
        foreach (var obj in allDefaultBehaviourObjs)
        {
            if (obj.name == name)
            {
                return obj;
            }
        }

        return null;
    }

    #endregion
}
