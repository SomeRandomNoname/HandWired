using Raylib_cs;
public class CircuitElement : Element
{
    public List<ConnectionPoint> connectionPoints = new();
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
    public void ActivateConnectionPoint(int index)
    {
        if (connectionPoints.Count <= index) return;

        connectionPoints[index].Activate();
    }
    public void DeActivateConnectionPoint(int index)
    {
        if (connectionPoints.Count <= index) return;

        connectionPoints[index].DeActivate();
    }
}

