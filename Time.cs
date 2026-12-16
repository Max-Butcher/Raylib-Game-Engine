using System.Diagnostics;

namespace SnakeGame;

public static class Time
{
    /// <summary>
    /// Keeps track of the time since application launch
    /// </summary>
    private static readonly Stopwatch stopwatch = new();

    static Time()
    {
        stopwatch.Start();
    }

    /// <summary>
    /// Time in seconds since application launch
    /// </summary>
    public static float time {get {return (float)stopwatch.Elapsed.TotalSeconds;}}

    /// <summary>
    /// Time in seconds between previous and current frame
    /// </summary>
    public static float deltaTime {get; private set;}

    private static float lastTime;
    public static void UpdateDeltaTime()
    {
        deltaTime = time - lastTime;
        lastTime = time;
    }

    public static float lastFixedUpdateTime = 0f;
    /// <summary>
    /// Determines if enough time has passed to call <c>FixedUpdate()</c> based on the <c>fixedUpdateRate</c> defined in <c>EngineStats</c>
    /// </summary>
    public static bool ShouldCallFixedUpdate()
    {
        if (Time.time - lastFixedUpdateTime >= 1f / EngineStats.fixedUpdateRate)
        {
            lastFixedUpdateTime = Time.time;
            return true;
        }
        return false;
    }
}
