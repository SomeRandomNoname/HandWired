using Raylib_cs;

public class UserUI
{
    public List<UIElement> activeElements = new();
    public List<UIElement> UIElements = new();
    public UserUI()
    {
        UIElements.Add(new UIElement(Raylib.LoadTexture("assets/missingtexture.png"), "Button"));
    }
    public void DrawAllElements()
    {
        foreach(UIElement el in activeElements)
        {
            el.Draw();
        }
    }
    public void activateElement(UIElement el)
    {
        activeElements.Add(el);
    }
}