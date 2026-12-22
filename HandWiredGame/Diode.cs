using Raylib_cs;

public class Diode : CircuitElement
{
    public bool isLitUp;
    public Diode() : base(Raylib.LoadTexture("assets/diode.png"))
    {
        isLitUp = false;
        int mid = this.Width / 2;
        AddConnectionPoint(mid - 15 - 10, this.Height - 20, ConnectionPoint.Direction.Input);
        AddConnectionPoint(mid + 15 - 10, this.Height - 20, ConnectionPoint.Direction.Output);
        sprite = Raylib.LoadTexture("assets/diode.png");
    }

    public void TurnOn()
    {
        isLitUp = true;

    }
    public void TurnOff()
    {
        isLitUp = false;
    }

    public override void Update()
    {
        if (connectionPoints[0].isActive)
        {
            TurnOn();
            connectionPoints[1].Activate();
        }
        else
        {
            TurnOff();
            connectionPoints[1].DeActivate();
        }
    }

    public override void Draw()
    {
        if (isLitUp) base.Draw();
        else base.Draw(new Color(90, 90, 90, 255));
    }

}