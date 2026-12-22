using System.Drawing;
using System.Numerics;
using Raylib_cs;

public class Wire
{
    public ConnectionPoint connectionFirst;
    public ConnectionPoint connectionSecond;

    public Wire(ConnectionPoint connectionFirst, ConnectionPoint connectionSecond)
    {
        this.connectionFirst = connectionFirst;
        this.connectionSecond = connectionSecond;
    }

    public void Draw()
    {
        if (connectionFirst != null && connectionSecond != null)
        {
            Raylib.DrawLineBezier(
                new Vector2(connectionFirst.X + 10, connectionFirst.Y + 10),
                 new Vector2(connectionSecond.X + 10, connectionSecond.Y + 10),
                 5, Raylib_cs.Color.Orange);
        }

    }

    public bool TryTransmit()
    {
        if (connectionFirst.direction == ConnectionPoint.Direction.Output
        && connectionSecond.direction == ConnectionPoint.Direction.Input
        && connectionFirst.isActive
        && !connectionSecond.isActive)
        {
            connectionSecond.Activate();
            return true;
        }
        if (connectionSecond.direction == ConnectionPoint.Direction.Output
        && connectionFirst.direction == ConnectionPoint.Direction.Input
        && connectionSecond.isActive
        && !connectionFirst.isActive)
        {
            connectionFirst.Activate();
            return true;
        }
        return false;
    }

}