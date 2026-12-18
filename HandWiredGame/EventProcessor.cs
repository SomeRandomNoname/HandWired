using Raylib_cs;

public class EventProcessor
{
    Element currentlyHeld = null;
    public EventProcessor()
    {
        
    }

    public void processEvents(Board board)
    {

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