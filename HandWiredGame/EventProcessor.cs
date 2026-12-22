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

        ProcessInput(board);
        
        DeactivateAllConnectionPoints(board);

        bool wiresChanged = true;
        while(wiresChanged)
        {
            board.Update();
            wiresChanged = false;
            foreach(Wire wire in board.allWires)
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

        //Draw wire to cursor
        if (selectedPoint != null)
        {
            Raylib.DrawLineBezier(new Vector2(selectedPoint.X + 10, selectedPoint.Y + 10), Raylib.GetMousePosition(), 5, Raylib_cs.Color.Orange);
        }

        
        
        board.Update();
    }

    public void ProcessInput(Board board)
    {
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
        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            currentlyHeld = null;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.F11)) Raylib.ToggleBorderlessWindowed();

        if (board.GetElementAt(Raylib.GetMousePosition()) is Button button)
        {
            if (Raylib.IsMouseButtonDown(MouseButton.Right))
            {
                button.Press();
            }
            else button.UnPress();
        }
        if (board.GetElementAt(Raylib.GetMousePosition()) is Switch sw)
        {
            if (Raylib.IsMouseButtonPressed(MouseButton.Right))
            {
                sw.Toggle();
            }
        }

    }

    public void DeactivateAllConnectionPoints(Board board)
    {
        //Deactivate all ConnectionPoints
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
    }
}