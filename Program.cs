using Raylib_cs;
using Engine;
using Engine.Rendering;
using Engine.Physics;
using System.Diagnostics.CodeAnalysis;

internal static class GameEngine
{
    [STAThread]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "LoadAssets dynamically scans for DefaultBehaviour subclasses, which is required for this application.")]
    public static void Main()
    {
        /// <summary>
        /// Enables MSAA 4x, sets the window to fullscreen, and initializes it with the title "Game"
        /// </summary>
        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(1600, 900, "Game");

        while (!Raylib.IsWindowReady()){};

        /// <summary>
        /// Loads all assets and calls <c>Start()</c> for all active objects using <c>DefaultBehaviour</c>
        /// </summary>
        Assets.LoadAssets();
        DefaultBehaviour.InitCollection(); // Putting after Assets.LoadAssets() saves time loading
        DefaultBehaviour.StartAll();

        /// <summary>
        /// The main game loop, which runs until the window is closed
        /// </summary>
        while (!Raylib.WindowShouldClose())
        {
            Time.UpdateDeltaTime();

            Physics.CalculateAndRun();

            if (Time.ShouldCallFixedUpdate())
            {
                DefaultBehaviour.FixedUpdateAll();
            }

            if (Time.ShouldCallFixedUpdate())
            {
                DefaultBehaviour.LateFixedUpdateAll();
            }

            DefaultBehaviour.UpdateAll();

            DefaultBehaviour.LateUpdateAll();

            Renderer.RenderAll();
        }

        Assets.UnloadAssets();
        Raylib.CloseWindow();
    }
}