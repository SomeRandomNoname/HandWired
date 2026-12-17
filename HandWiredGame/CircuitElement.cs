using Raylib_cs;

class CircuitElement : Element
{
    List<ConnectionPoint> connectionPoints = new();
    public CircuitElement(Texture2D sprite, Board board) : base(sprite, board)
    {

    }

    public void AddConnectionPoint(Board board)
    {
        connectionPoints.Add(new ConnectionPoint(55, 70, board));
        connectionPoints.Add(new ConnectionPoint(25, 70, board));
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
    bool isConnected;
    public int Xoffset;
    public int Yoffset;
    public ConnectionPoint(int Xoffset, int Yoffset, Board board) : base(Raylib.LoadTexture("graycircle.png"), board, 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
    }
}