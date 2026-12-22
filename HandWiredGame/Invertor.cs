using Raylib_cs;

public class Invertor : CircuitElement
{
    public Invertor() : base(Raylib.LoadTexture("assets/invertor.png"))
    {
        AddConnectionPoint(0, Height / 2, ConnectionPoint.Direction.Input);
        AddConnectionPoint(Width, Height / 2, ConnectionPoint.Direction.Output);
    }

    public override void Update()
    {
        if (connectionPoints[0].isActive)
        {
            connectionPoints[1].DeActivate();
        }
        else
        {
            connectionPoints[1].Activate();
        }
    }
}