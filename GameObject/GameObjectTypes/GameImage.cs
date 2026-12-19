using Raylib_cs;

namespace Engine.Objects.ObjectTypes;

public class GameImage : GameObject
{
    public Texture2D image;
    public Color tint;

    public GameImage(string imagePath, Color? tint = null)
    {
        image = Raylib.LoadTexture(imagePath);
        this.tint = tint ?? Color.White;
    }
}