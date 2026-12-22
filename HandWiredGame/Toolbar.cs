using System.Diagnostics.Tracing;
using Raylib_cs;

enum itemType
    {
        None,
        Button,
        Diode,
        Switch,
        MemoryCell,
        Transistor,
    }

public class Toolbar : UIElement
{
    int toolbarHeight;

    record ToolbarSlot(Rectangle bounds);
    public List<ToolbarItem> slots = new();
    public Toolbar() : base()
    {
        Rectangle toolbarItemBounds = new Rectangle(0, 0, 200, 200);
        toolbarHeight = Raylib.GetScreenHeight() / 10;
        slots.Add(new ToolbarItem(new Button(), toolbarHeight));
        slots.Add(new ToolbarItem(new Diode(), toolbarHeight));
        slots.Add(new ToolbarItem(new Switch(), toolbarHeight));
        slots.Add(new ToolbarItem(new MemoryCell(), toolbarHeight));
        slots.Add(new ToolbarItem(new Transistor(), toolbarHeight));
    }

    public override void Draw()
    {
        int scrHeight = Raylib.GetScreenHeight();
        int scrWidth = Raylib.GetScreenWidth();
        Raylib.DrawRectangleGradientV(0, scrHeight - toolbarHeight, scrWidth, toolbarHeight, Color.Purple, Color.DarkPurple);
        Raylib.DrawRectangle(0, scrHeight - toolbarHeight, scrWidth, 5, Color.Black);
        int xPos = 10;
        foreach (ToolbarItem item in slots)
        {
            item.Draw(xPos, scrHeight - toolbarHeight + 5);
            xPos += toolbarHeight + 20;
        }
    }
}

public class ToolbarItem : UIElement, IDraggable
{
    Element elTemplate;
    public ToolbarItem(Element sourceElement, int toolbarHeight)
    {
        elTemplate = sourceElement;
        Width = toolbarHeight - 5;
        Height = toolbarHeight - 5;
        sprite = sourceElement.GetSprite();
    }
    public void OnLMBDown(Board board, ref Element currentlyHeld)
    {
        Element el = (Element)Activator.CreateInstance(elTemplate.GetType());
        board.AddElement(el);
        Console.WriteLine("Grabben an element");
        currentlyHeld = el;
    }
}
