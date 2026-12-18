using Raylib_cs;
public class ConnectionPoint : Element
{
    public ConnectionPoint connectedTo;
    public int Xoffset;
    public int Yoffset;
    public ConnectionPoint(int Xoffset, int Yoffset, Board board) : base(Raylib.LoadTexture("assets/graycircle.png"), board, 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        connectedTo = null;
    }
    public override void Draw()
    {
        base.Draw();
    }
}