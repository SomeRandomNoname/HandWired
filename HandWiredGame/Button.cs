using Raylib_cs;

public class Button : CircuitElement, IClickable
{
    public bool isPressed;
    public Button() : base(Raylib.LoadTexture("assets/button.png"))
    {
        isPressed = false;
        AddConnectionPoint((this.Width / 2) - 10, this.Height - 20, ConnectionPoint.Direction.Output);
    }

    public override void Update()
    {
        if (isPressed) ActivateConnectionPoint(0);
        else DeActivateConnectionPoint(0);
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