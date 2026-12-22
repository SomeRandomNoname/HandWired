using System.Numerics;
using Raylib_cs;

public class Element

{
    public int X;
    public int Y;
    public int Width;
    public int Height;

    protected Texture2D sprite;

    public Element(Texture2D sprite)
    {
        X = 200; Y = 200; Width = 100; Height = 100;
        this.sprite = sprite;
    }
    public Element(Texture2D sprite, int Width, int Height)
    {
        X = 200;
        Y = 200;
        this.Width = Width;
        this.Height = Height;
        this.sprite = sprite;
    }

    public Texture2D GetSprite()
    {
        return sprite;
    }

    public void UpdateCoordinates(int x, int y)
    {
        X = x;
        Y = y;
    }
    virtual public void Draw()
    {
        Rectangle source = new Rectangle(0, 0, sprite.Width, sprite.Height);
        Rectangle dest = new Rectangle(X, Y, Width, Height);
        Raylib.DrawTexturePro(sprite, source, dest, Vector2.Zero, 0, Color.White);
    }
    virtual public void Draw(Color tint)
    {
        Rectangle source = new Rectangle(0, 0, sprite.Width, sprite.Height);
        Rectangle dest = new Rectangle(X, Y, Width, Height);
        Raylib.DrawTexturePro(sprite, source, dest, Vector2.Zero, 0, tint);
    }
    virtual public void Draw(int offsetX, int offsetY)
    {
        Rectangle source = new Rectangle(0, 0, sprite.Width, sprite.Height);
        Rectangle dest = new Rectangle(X - offsetX, Y - offsetY, Width, Height);
        Raylib.DrawTexturePro(sprite, source, dest, Vector2.Zero, 0, Color.White);
    }
}