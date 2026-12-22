using System.Data;
using Raylib_cs;

public class Switch : CircuitElement
{
    bool isTurnedOn;
    public Switch() : base(Raylib.LoadTexture("assets/switch.png"))
    {
        isTurnedOn = false;
        AddConnectionPoint(Width / 2, Height - 10);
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

    public override void Update()
    {
        if (isTurnedOn) connectionPoints[0].Activate();
    }

}