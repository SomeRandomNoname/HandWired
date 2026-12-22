using System.Data;
using Raylib_cs;

public class Switch : CircuitElement, IClickableRMB
{
    bool isTurnedOn;
    public Switch() : base(Raylib.LoadTexture("assets/switch.png"))
    {
        isTurnedOn = false;
        AddConnectionPoint(Width / 2, Height - 10, ConnectionPoint.Direction.Output);
    }

    public void Toggle()
    {
        if (isTurnedOn)
        {
            connectionPoints[0].DeActivate();
            isTurnedOn = false;
        }
        else
        {
            connectionPoints[0].Activate();
            isTurnedOn = true;
        }
    }

    public void OnRMBPressed()
    {
        Toggle();
    }


    public override void Update()
    {
        if (isTurnedOn) connectionPoints[0].Activate();
    }

    public override void Draw()
    {
        if (!isTurnedOn) base.Draw();
        else base.Draw(new Color(90, 90, 90, 255));
        //Raylib.DrawRectangleLines(X, Y, Width, Height, Color.Red);
    }

}