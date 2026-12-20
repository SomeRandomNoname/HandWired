using Raylib_cs;

public class UIElement : Element
{
    string name;
    public UIElement(Texture2D sprite, string name) : base(sprite)
    {
        this.name = name;
    }
    
}