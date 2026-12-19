using System.Numerics;
using Raylib_cs;

public class Board
{
    public List<Element> activeElements = new();
    public Board()
    {

    }
    public void AddElement(Element el)
    {
        activeElements.Add(el);
    }
    public void DrawAllElements()
    {
        for (int i = 0; i < activeElements.Count; i++)
        {
            activeElements[i].Draw();
        }
    }

    public Element GetElementAt(Vector2 point)
    {
        for (int i = activeElements.Count - 1; i >= 0; i--)
        {
            Element el = activeElements[i];
            Rectangle rect = new Rectangle(el.X, el.Y, el.Width, el.Height);
            if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), rect)) return el;
        }
        return null;
    }
    public List<Element> GetAllElementsAt(Vector2 point)
    {
        List<Element> elementsAt = new();
        for (int i = activeElements.Count - 1; i >= 0; i--)
        {
            Element el = activeElements[i];
            Rectangle rect = new Rectangle(el.X, el.Y, el.Width, el.Height);
            if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), rect)) elementsAt.Add(el);
        }
        return elementsAt;
    }
}