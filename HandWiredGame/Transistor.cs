using Raylib_cs;

class Transistor : CircuitElement
{
    public Transistor() : base(Raylib.LoadTexture("assets/transistor.png"), 150, 150)
    {
        int mid = Width / 2;
        int interval = 25;
        AddConnectionPoint(mid, Height - Height / 8, ConnectionPoint.Direction.Input);
        AddConnectionPoint(mid - interval, Height - Height / 8, ConnectionPoint.Direction.Input);
        AddConnectionPoint(mid + interval, Height - Height / 8, ConnectionPoint.Direction.Output);
    }

    public override void Update()
    {
        if (connectionPoints[0].isActive && connectionPoints[1].isActive)
        {
            connectionPoints[2].Activate();
        }
        else connectionPoints[2].DeActivate();
    }
}