using Raylib_cs;

public class Diode : CircuitElement
{
    public bool isLitUp;
    Texture2D turnedOnSprite;
    Texture2D turnedOffSprite;
    public Diode(Board board) : base(Raylib.LoadTexture("assets/diode.png"))
    {
        isLitUp = false;
        AddConnectionPoint(55, 70);
        AddConnectionPoint(25, 70);
        turnedOnSprite = Raylib.LoadTexture("assets/diode.png");
        Image turnedOffImage = Raylib.LoadImage("assets/diode.png");
        Raylib.ImageColorTint(ref turnedOffImage, new Color(90, 90, 90, 255));
        turnedOffSprite = Raylib.LoadTextureFromImage(turnedOffImage);
        sprite = turnedOffSprite;
    }

    public void TurnOn()
    {
        isLitUp = true;
        sprite = turnedOnSprite;

    }
    public void TurnOff()
    {
        isLitUp = false;
        sprite = turnedOffSprite;
    }

}