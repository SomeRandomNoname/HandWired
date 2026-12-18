using System.Drawing;
using System.Numerics;
using Raylib_cs;

public class Wire : Element
{
    ConnectionPoint from;
    ConnectionPoint to;

    public Wire(Board board, ConnectionPoint from, ConnectionPoint to) : base(board)
    {
        this.from = from;
        this.to = to;
    }

    override public void Draw()
    {
        if (from != null && to != null)
        {
            Raylib.DrawLineBezier(new Vector2(from.X + 10, from.Y + 10), new Vector2(to.X + 10, to.Y + 10), 5, Raylib_cs.Color.Orange);
        }
        
    }

}