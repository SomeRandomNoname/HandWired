using Raylib_cs;
public class ConnectionPoint : Element
{
    public bool isActive;
    public int Xoffset;
    public int Yoffset;
    public ConnectionPoint(int Xoffset, int Yoffset) : base(Raylib.LoadTexture("assets/graycircle.png"), 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        isActive = false;
    }
    public ConnectionPoint(int Xoffset, int Yoffset, Texture2D texture) : base(texture, 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        isActive = false;
    }
    public override void Draw()
    {
        base.Draw();
        //Raylib.DrawRectangleLines(X, Y, Width, Height, Color.Red);
    }

    public void Activate()
    {
        isActive = true;
    }
    public void DeActivate()
    {
        isActive = false;
    }
}