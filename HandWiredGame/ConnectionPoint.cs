using Raylib_cs;
public class ConnectionPoint : Element
{
    public enum Direction
    {
        Input,
        Output
    }
    public bool isActive;
    public int Xoffset;
    public int Yoffset;
    public Direction direction;
    public ConnectionPoint(int Xoffset, int Yoffset, Direction direction) : base(Raylib.LoadTexture("assets/graycircle.png"), 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        isActive = false;
        this.direction = direction;
    }
    public ConnectionPoint(int Xoffset, int Yoffset, Texture2D texture, Direction direction) : base(texture, 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        isActive = false;
        this.direction = direction;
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