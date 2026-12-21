using Raylib_cs;

public class Diode : CircuitElement
{
    public bool isLitUp;
    public Diode(Board board) : base(Raylib.LoadTexture("assets/diode.png"))
    {
        isLitUp = false;
        AddConnectionPoint(this.Width / 2 - 10, 70);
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
        if (connectionPoints[0].isActive) TurnOn();
        else TurnOff();
    }

    public override void Draw()
    {
        if (isLitUp) base.Draw();
        else base.Draw(new Color(90, 90, 90, 255));
    }

}