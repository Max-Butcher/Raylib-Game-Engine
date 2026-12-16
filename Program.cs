using Raylib_cs;
using SnakeGame;

internal static class Snake
{
    [STAThread]
    public static void Main()
    {
        Raylib.SetConfigFlags(ConfigFlags.FullscreenMode);
        Raylib.InitWindow(0, 0, "Snake");

        Assets.LoadAssets();

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}