using Raylib_cs;
using System.Drawing;
using System.Numerics;
public class CircuitElement : Element
{
    public List<ConnectionPoint> connectionPoints = new();
    public CircuitElement(Texture2D sprite) : base(sprite)
    {

    }
    public CircuitElement(Texture2D sprite, int width, int height) : base(sprite, width, height)
    {

    }

    public void AddConnectionPoint(int Xoffset, int Yoffset, ConnectionPoint.Direction direction)
    {
        connectionPoints.Add(new ConnectionPoint(Xoffset, Yoffset, direction));
    }

    public override void Draw()
    {
        base.Draw();
        foreach (ConnectionPoint point in connectionPoints)
        {
            point.UpdateCoordinates(X + point.Xoffset - point.Width / 2, Y + point.Yoffset - point.Height / 2);
            point.Draw();
        }
    }
    virtual public void Draw(Raylib_cs.Color tint)
    {
        base.Draw(tint);
        foreach (ConnectionPoint point in connectionPoints)
        {
            point.UpdateCoordinates(X + point.Xoffset - point.Width / 2, Y + point.Yoffset - point.Height / 2);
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

    virtual public void Update()
    {
        
    }
}

