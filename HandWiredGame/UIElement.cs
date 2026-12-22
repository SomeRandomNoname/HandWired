using Raylib_cs;
using System.Numerics;

public class UIElement : Element
{
    string name;
    int X, Y;
    public UIElement() : base(Raylib.LoadTexture("assets/missingtexture.png"))
    {

    }
    public UIElement(Texture2D sprite) : base(sprite)
    {

    }
    virtual public void Draw(int x, int y)
    {
        UpdateCoordinates(x, y);
        Rectangle source = new Rectangle(0, 0, sprite.Width, sprite.Height);
        Rectangle dest = new Rectangle(x, y, Width, Height);
        Raylib.DrawTexturePro(sprite, source, dest, Vector2.Zero, 0, Color.White);
        Raylib.DrawRectangleLines(x, y, Width, Height, Color.Yellow);
    }
    
}