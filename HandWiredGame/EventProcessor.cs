using Raylib_cs;
using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

public class EventProcessor
{
    Element currentlyHeld;
    ConnectionPoint selectedPoint;
    public EventProcessor()
    {
        
    }

    public void processEvents(Board board, UserUI userUI)
    {
        
        userUI.DrawAllElements();

        ProcessInput(board, userUI);
        
        DeactivateAllInputConnectionPoints(board);

        board.Update();

        //Recalculate all wire signals
        bool wiresChanged = true;
        while (wiresChanged)
        {
            wiresChanged = false;
            foreach (Wire wire in board.allWires)
            {
                if (wire.TryTransmit())
                {
                    wiresChanged = true;
                    board.Update();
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
    }

    public void ProcessInput(Board board, UserUI userUI)
    {
        if (Raylib.IsMouseButtonDown(MouseButton.Left))
        {
            //For regular IDraggable elements
            if (board.GetElementAt(Raylib.GetMousePosition()) is IDraggable el && currentlyHeld == null)
            {
                el.OnLMBDown(board, ref currentlyHeld);
            }
            //For UserUI IDraggable elements
            if (userUI.GetElementAt(Raylib.GetMousePosition()) is IDraggable uiEl && currentlyHeld == null)
            {
                uiEl.OnLMBDown(board, ref currentlyHeld);
            }
            //If we are holding something, move it with the cursor
            if (currentlyHeld != null)
            {
                currentlyHeld.UpdateCoordinates(
                    (int)Raylib.GetMousePosition().X - (currentlyHeld.Width / 2),
                    (int)Raylib.GetMousePosition().Y - (currentlyHeld.Height / 2));
            }
        }
        //On releasing the currently held item
        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            currentlyHeld = null;
        }
        //Toggle fullscreen
        if (Raylib.IsKeyPressed(KeyboardKey.F11)) Raylib.ToggleBorderlessWindowed();

        if (Raylib.IsMouseButtonDown(MouseButton.Right))
        {
            if (board.GetElementAt(Raylib.GetMousePosition()) is IClickableRMB el)
            {
                el.OnRMBPressed();
            }
        }
        if (Raylib.IsMouseButtonReleased(MouseButton.Right))
        {
            if (board.GetElementAt(Raylib.GetMousePosition()) is IClickableRMB el)
            {
                el.OnRMBReleased();
            }
        }
    }

    public void DeactivateAllInputConnectionPoints(Board board)
    {
        //Deactivate all ConnectionPoints
        foreach(Element el in board.activeElements)
        {
            if (el is not CircuitElement circEl) continue;
            foreach(ConnectionPoint point in circEl.connectionPoints)
            {
                if (point.direction == ConnectionPoint.Direction.Input) point.DeActivate();
            }
        }
    }
}