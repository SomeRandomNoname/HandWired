using Raylib_cs;

public class Toolbar : UIElement
{
    public Toolbar() : base()
    {
        
    }

    public override void Draw()
    {
        Raylib.DrawRectangleGradientV(0, Raylib.GetScreenHeight() - 100, Raylib.GetScreenWidth(), 100, Color.Purple, Color.DarkPurple);
    }
}