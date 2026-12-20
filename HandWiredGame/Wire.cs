using System.Drawing;
using System.Numerics;
using Raylib_cs;

public class Wire : Element
{
    public ConnectionPoint connectionFirst;
    public ConnectionPoint connectionSecond;

    public Wire(ConnectionPoint connectionFirst, ConnectionPoint connectionSecond) : base()
    {
        this.connectionFirst = connectionFirst;
        this.connectionSecond = connectionSecond;
    }

    override public void Draw()
    {
        if (connectionFirst != null && connectionSecond != null)
        {
            Raylib.DrawLineBezier(
                new Vector2(connectionFirst.X + 10, connectionFirst.Y + 10),
                 new Vector2(connectionSecond.X + 10, connectionSecond.Y + 10),
                 5, Raylib_cs.Color.Orange);
        }
        
    }

}