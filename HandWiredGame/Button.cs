using Raylib_cs;

public class Button : CircuitElement
{
    public bool isPressed;
    Texture2D upSprite;
    Texture2D downSprite;
    public Button(Board board) : base(Raylib.LoadTexture("assets/button.png"))
    {
        isPressed = false;
        
        upSprite = Raylib.LoadTexture("assets/button.png");
        Image turnedOffImage = Raylib.LoadImage("assets/button.png");
        AddConnectionPoint((this.Width / 2) - 10, this.Height - 20);
        Raylib.ImageColorTint(ref turnedOffImage, new Color(90, 90, 90, 255));
        downSprite = Raylib.LoadTextureFromImage(turnedOffImage);
        sprite = upSprite;
    }

    public void Press()
    {
        isPressed = true;
        sprite = downSprite;

    }
    public void UnPress()
    {
        isPressed = false;
        sprite = upSprite;
    }

    public override void Update()
    {
        if (isPressed) ActivateConnectionPoint(0);
        else DeActivateConnectionPoint(0);
    }

}