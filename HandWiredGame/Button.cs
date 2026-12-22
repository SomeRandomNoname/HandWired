using Raylib_cs;

public class Button : CircuitElement, IClickableRMB
{
    public bool isPressed;
    public Button() : base(Raylib.LoadTexture("assets/button.png"))
    {
        isPressed = false;
        AddConnectionPoint(this.Width / 2, this.Height - 20, ConnectionPoint.Direction.Output);
    }

    public override void Update()
    {
        if (isPressed) connectionPoints[0].Activate();
        else connectionPoints[0].DeActivate();
    }

    public void OnRMBPressed()
    {
        isPressed = true;
    }
    public void OnRMBReleased()
    {
        isPressed = false;
    }

    public override void Draw()
    {
        if (!isPressed) base.Draw();
        else base.Draw(new Color(90, 90, 90, 255));
    }

}