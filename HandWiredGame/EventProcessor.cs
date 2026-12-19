using Raylib_cs;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;

public class EventProcessor
{
    Element currentlyHeld = null;
    ConnectionPoint selectedPoint = null;
    public EventProcessor()
    {
        
    }

    public void processEvents(Board board)
    {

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
            //Get all elements on cursor
            List<Element> allElementsAt = board.GetAllElementsAt(Raylib.GetMousePosition());

            foreach(Element el in allElementsAt)
            {
                if (el is ConnectionPoint point)
                {
                    if (selectedPoint == null)
                    {
                        selectedPoint = point;
                        break;
                    }
                    if (selectedPoint != null)
                    {
                        selectedPoint.ConnectTo(point, board);
                        selectedPoint = null;
                        break;
                    }
                }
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