using Raylib_cs;
using System.Numerics;

public class UserUI
{
    public List<UIElement> activeElements = new();
    public List<UIElement> UIElements = new();
    public UserUI()
    {
        UIElements.Add(new Toolbar());
    }
    public void DrawAllElements()
    {
        foreach (UIElement el in activeElements)
        {
            el.Draw();
        }
    }
    public void activateElement(UIElement el)
    {
        activeElements.Add(el);
    }
    public UIElement GetElementAt(Vector2 point)
    {
        for (int i = activeElements.Count - 1; i >= 0; i--)
        {
            UIElement el = activeElements[i];
            Rectangle rect = new Rectangle(el.X, el.Y, el.Width, el.Height);
            if (el is Toolbar toolbar)
            {
                foreach (ToolbarItem item in toolbar.slots)
                {
                    if (Raylib.CheckCollisionPointRec(point, new Rectangle(item.X, item.Y, item.Width, item.Height))) return item;
                }
            }
            if (Raylib.CheckCollisionPointRec(point, rect)) return el;
        }
        return null;
    }
}