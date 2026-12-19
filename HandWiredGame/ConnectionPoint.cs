using Raylib_cs;
public class ConnectionPoint : Element
{
    public bool isActive;
    public ConnectionPoint connectedTo;
    public List<Wire> wires = new();
    public int Xoffset;
    public int Yoffset;
    public ConnectionPoint(int Xoffset, int Yoffset, Board board) : base(Raylib.LoadTexture("assets/graycircle.png"), board, 20, 20)
    {
        this.Xoffset = Xoffset;
        this.Yoffset = Yoffset;
        connectedTo = null;
        isActive = false;
    }
    public override void Draw()
    {
        base.Draw();
    }

    public void ConnectTo(ConnectionPoint point, Board board)
    {
        connectedTo = point;
        wires.Add(new Wire(board, this, connectedTo));
    }

    public void Activate()
    {
        isActive = true;
        if (connectedTo == null) return;
        connectedTo.isActive = true;
    }
    public void DeActivate()
    {
        isActive = false;
        if (connectedTo == null) return;
        connectedTo.isActive = false;
    }
}