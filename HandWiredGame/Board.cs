using System.Net;
using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;

public class Board
{
    public List<Element> activeElements = new();
    public List<Wire> allWires = new();
    public Board()
    {

    }
    public void AddElement(Element el)
    {
        activeElements.Add(el);
    }
    public void AddElement(Wire wire)
    {
        allWires.Add(wire);
    }
    public void DrawAllElements()
    {
        foreach(Element el in activeElements) el.Draw();
        foreach(Wire wire in allWires) wire.Draw();
    }

    public Element GetElementAt(Vector2 point)
    {
        for (int i = activeElements.Count - 1; i >= 0; i--)
        {
            Element el = activeElements[i];
            Rectangle rect = new Rectangle(el.X, el.Y, el.Width, el.Height);
            if (Raylib.CheckCollisionPointRec(point, rect)) return el;
        }
        return null;
    }
    public List<Element> GetAllElementsAt(Vector2 point)
    {
        List<Element> elementsAt = new();
        foreach(Element el in activeElements)
        {
            Rectangle elementHitbox = new Rectangle(el.X, el.Y, el.Width, el.Height);
            if (!Raylib.CheckCollisionPointRec(point, elementHitbox)) continue;

            if (el is not CircuitElement circEl)
            {
                elementsAt.Add(el);
                continue;
            }
            
            foreach(ConnectionPoint conPoint in circEl.connectionPoints)
            {
                Rectangle conPointRect = new Rectangle(conPoint.X, conPoint.Y, conPoint.Width, conPoint.Height);
                if (Raylib.CheckCollisionPointRec(point, conPointRect)) elementsAt.Add(conPoint);
            }
        }
        return elementsAt;
    }

    public bool RemoveWire(ConnectionPoint connectionFirst, ConnectionPoint connectionSecond)
    {
        Wire wire = FindWire(connectionFirst, connectionSecond);
        if (wire == null) return false;

        allWires.Remove(wire);
        return true;
        
    }
    public void RemoveWire(Wire wireToRemove)
    {
        allWires.Remove(wireToRemove);
    }
    public Wire FindWire(ConnectionPoint connectionFirst, ConnectionPoint connectionSecond)
    {
        foreach(Wire wire in allWires)
        {
            if ((wire.connectionFirst == connectionFirst
            && wire.connectionSecond == connectionSecond) || (wire.connectionSecond == connectionFirst
            && wire.connectionFirst == connectionSecond))
            {
                return wire;
            }
        }
        return null;
    }

    public void Update()
    {
        foreach (Element el in activeElements)
        {
            if (el is CircuitElement circEl) circEl.Update(); 
        }
    }
}