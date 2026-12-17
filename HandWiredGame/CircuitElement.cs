using Raylib_cs;

public class CircuitElement : Element
{
    protected List<ConnectionPoint> connectionPoints = new();
    public CircuitElement(Texture2D sprite, Board board) : base(sprite, board)
    {

    }

    public void AddConnectionPoint(int Xoffset, int Yoffset, Board board)
    {
        connectionPoints.Add(new ConnectionPoint(Xoffset, Yoffset, board));
    }

    public override void Draw()
    {
        base.Draw();
        foreach (ConnectionPoint point in connectionPoints)
        {
            point.UpdateCoordinates(X + point.Xoffset, Y + point.Yoffset);
            point.Draw();
        }
    }
}

public class ConnectionPoint : Element
{
    public ConnectionPoint connectedTo;
    public int Xoffset;
    public int Yoffset;
    public ConnectionPoint(int Xoffset, int Yoffset, Board board) : base(Raylib.LoadTexture("graycircle.png"), board, 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        connectedTo = null;
    }
}