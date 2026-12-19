namespace Engine.Objects.ObjectTypes;

public class GameText : GameObject
{
    public string text;
    public float fontSize;
    public Raylib_cs.Font font;
    public float spacing;
    public Raylib_cs.Color color;

    public GameText(string text, float fontSize = 128f, Raylib_cs.Font? font = null, float spacing = 2f, Raylib_cs.Color? color = null)
    {
        this.text = text;
        this.fontSize = fontSize;
        this.font = font ?? Assets.tomorrowFont;
        this.spacing = spacing;
        this.color = color ?? Raylib_cs.Color.White;
    }
}