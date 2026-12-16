using Raylib_cs;
using SnakeGame;

internal static class Engine
{
    [STAThread]
    public static void Main()
    {
        /// <summary>
        /// Sets the window to fullscreen and initializes it with the title "Game"
        /// </summary>
        Raylib.SetConfigFlags(ConfigFlags.FullscreenMode);
        Raylib.InitWindow(0, 0, "Game");

        /// <summary>
        /// Loads all assets and calls <c>Start()</c> for all active objects using <c>DefaultBehaviour</c>
        /// </summary>
        Assets.LoadAssets();
        DefaultBehaviour.StartAll();

        /// <summary>
        /// The main game loop, which runs until the window is closed
        /// </summary>
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            Time.UpdateDeltaTime();

            DefaultBehaviour.UpdateAll();

            if (Time.ShouldCallFixedUpdate())
            {
                DefaultBehaviour.FixedUpdateAll();
            }

            DefaultBehaviour.LateUpdateAll();

            if (Time.ShouldCallFixedUpdate())
            {
                DefaultBehaviour.LateFixedUpdateAll();
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}