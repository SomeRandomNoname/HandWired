using Raylib_cs;
using System.Drawing;
using System.Numerics;
public class CircuitElement : Element, IDraggable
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

    //Moving the Circuit Elements (copied from the EventProcessor)
    public void OnLMBDown(Board board, ref Element currentlyHeld)
    {
        if (board.GetElementAt(Raylib.GetMousePosition()) != null
        && currentlyHeld == null)
        {
            currentlyHeld = board.GetElementAt(Raylib.GetMousePosition());
        }
        if (currentlyHeld != null)
        {
            currentlyHeld.UpdateCoordinates(
            (int)Raylib.GetMousePosition().X - (currentlyHeld.Width / 2),
            (int)Raylib.GetMousePosition().Y - (currentlyHeld.Height / 2));
        }
    }
}

