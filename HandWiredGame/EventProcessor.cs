using Raylib_cs;
using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

public class EventProcessor
{
    Element currentlyHeld = null;
    ConnectionPoint selectedPoint = null;
    public EventProcessor()
    {
        
    }

    public void processEvents(Board board, UserUI userUI)
    {

        userUI.DrawAllElements();

        bool wiresChanged = true;
        foreach(Element el in board.activeElements)
        {
            if (el is CircuitElement circEl)
            {
                foreach(ConnectionPoint point in circEl.connectionPoints)
                {
                    point.DeActivate();
                }
            }
        }

        //Processing Button Pressing
        foreach(Element element in board.activeElements)
        {
            if (element is CircuitElement el)
            {
                if (el is Button butt)
                {
                    if (butt.isPressed)
                    {
                        butt.ActivateConnectionPoint(0);
                    }
                    else butt.DeActivateConnectionPoint(0);
                }
            }
        }

        while(wiresChanged)
        {
            wiresChanged = false;
            foreach(Element el in board.activeElements)
            {
                if (el is Wire wire)
                {
                    if (wire.connectionFirst.isActive && !wire.connectionSecond.isActive)
                    {
                        wire.connectionSecond.Activate();
                        wiresChanged = true;
                    }
                    else if (wire.connectionSecond.isActive && !wire.connectionFirst.isActive)
                    {
                        wire.connectionFirst.Activate();
                        wiresChanged = true;
                    }
                    else wiresChanged = false;
                }
            }
        }
        

        foreach(Element element in board.activeElements)
        {
            if (element is CircuitElement el)
            {
                if (el is Diode diode)
                {
                    if (diode.connectionPoints[1].isActive)
                    {
                        diode.TurnOn();
                    }
                    else diode.TurnOff();
                }
            }
        }


        //Processing Wire Creation
        if (Raylib.IsKeyPressed(KeyboardKey.C))
        {
            List<Element> allElementsAtMouse = board.GetAllElementsAt(Raylib.GetMousePosition());
            foreach (Element el in allElementsAtMouse)
            {
                if (el is not ConnectionPoint point) continue;
                //If we havent selected anything yet
                if (selectedPoint == null)
                {
                    selectedPoint = point;
                    break;
                }
                //Unselecting the point
                if (selectedPoint == point)
                {
                    selectedPoint = null;
                    break;
                }
                //If we are trying to connect points that are already connected
                if (board.RemoveWire(selectedPoint, point))
                {
                    selectedPoint = null;
                    break;
                }
                //If we are trying to connect points that arent connected yet
                board.AddElement(new Wire(selectedPoint, point));
                selectedPoint = null;
            }
        }

        if (selectedPoint != null)
        {
            Raylib.DrawLineBezier(new Vector2(selectedPoint.X + 10, selectedPoint.Y + 10), Raylib.GetMousePosition(), 5, Raylib_cs.Color.Orange);
        }

        //Processing LMB
        if (Raylib.IsMouseButtonDown(MouseButton.Left))
        {
            if (board.GetElementAt(Raylib.GetMousePosition()) != null
            && currentlyHeld == null)
            {
                currentlyHeld = board.GetElementAt(Raylib.GetMousePosition());
            }

            if (currentlyHeld != null)
            {
                currentlyHeld.UpdateCoordinates(
                    (int)Raylib.GetMousePosition().X - (currentlyHeld.Width / 2),
                    (int)Raylib.GetMousePosition().Y - (currentlyHeld.Height / 2));
            }   

            
        }
        if (board.GetElementAt(Raylib.GetMousePosition()) is Button button)
        {
            if (Raylib.IsMouseButtonDown(MouseButton.Right))
            {
                button.Press();
            }
            else button.UnPress();
        }
        

        
        
        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            currentlyHeld = null;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.F11)) Raylib.ToggleBorderlessWindowed();

        //Processing B
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            foreach (Element el in board.activeElements)
            {
                if (el is Diode diode) diode.TurnOn();
            }
        }
        if (Raylib.IsKeyReleased(KeyboardKey.B))
        {
            foreach (Element el in board.activeElements)
            {
                if (el is Diode diode) diode.TurnOff();
            }
        }

        
    }
}