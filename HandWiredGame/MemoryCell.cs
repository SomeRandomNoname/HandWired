using System.Data;
using Raylib_cs;

public class MemoryCell : CircuitElement
{
    bool isTurnedOn;
    public MemoryCell() : base(Raylib.LoadTexture("assets/switch.png"))
    {
        isTurnedOn = false;
        AddConnectionPoint(0, Height / 2, ConnectionPoint.Direction.Input);

        AddConnectionPoint(Width, Height / 2, ConnectionPoint.Direction.Output);
        
        AddConnectionPoint(Width / 2, Height, ConnectionPoint.Direction.Input); 
    }

    // public void Toggle()
    // {
    //     if (isTurnedOn)
    //     {
    //         connectionPoints[0].DeActivate();
    //         isTurnedOn = false;
    //     }
    //     else
    //     {
    //         connectionPoints[0].Activate();
    //         isTurnedOn = true;
    //     }
    // }
    public override void Update()
    {
        if (connectionPoints[0].isActive) isTurnedOn = true;
        if (isTurnedOn) connectionPoints[1].Activate();
        else connectionPoints[1].DeActivate();
        if (connectionPoints[2].isActive)
        {
            isTurnedOn = false;
        }
    }

    public override void Draw()
    {
        if (!isTurnedOn) base.Draw();
        else base.Draw(new Color(90, 90, 90, 255));
        //Raylib.DrawRectangleLines(X, Y, Width, Height, Color.Red);
    }

}