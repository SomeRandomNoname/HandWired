using System.Linq.Expressions;
using Microsoft.VisualBasic;
using Raylib_cs;

namespace HandWired;

internal static class HandWired
{
    // STAThread is required if you deploy using NativeAOT on Windows
    // See https://github.com/raylib-cs/raylib-cs/issues/301
    [System.STAThread]

    
    public static void Main()
    {
        Raylib.InitWindow(1920 / 2, 1080 / 2, "HandWired");
        Raylib.SetTargetFPS(60);

        Element currentlyHeld = null;

        Board gameBoard = new Board();
        gameBoard.AddElement(new Element(Raylib.LoadTexture("transistor.png"), gameBoard));
        gameBoard.AddElement(new Element(Raylib.LoadTexture("redcircle.png"), gameBoard));
        gameBoard.AddElement(new Diode(gameBoard));
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();


            Raylib.ClearBackground(Color.DarkPurple);

            if (Raylib.IsMouseButtonDown(MouseButton.Left)
            && gameBoard.GetElementAt(Raylib.GetMousePosition()) != null
            && currentlyHeld == null)
            {
                currentlyHeld = gameBoard.GetElementAt(Raylib.GetMousePosition());
            }
            if (Raylib.IsMouseButtonDown(MouseButton.Left) && currentlyHeld != null)
            {
                currentlyHeld.UpdateCoordinates(
                    (int)Raylib.GetMousePosition().X - (currentlyHeld.Width / 2),
                    (int)Raylib.GetMousePosition().Y - (currentlyHeld.Height / 2));
            }
            if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            {
                currentlyHeld = null;
            }
            if (Raylib.IsKeyPressed(KeyboardKey.F11)) Raylib.ToggleBorderlessWindowed();

            if (Raylib.IsKeyPressed(KeyboardKey.B))
            {
                foreach (Element el in gameBoard.activeElements)
                {
                    if (el is Diode diode) diode.TurnOn();
                }
            }
            if (Raylib.IsKeyReleased(KeyboardKey.B))
            {
                foreach (Element el in gameBoard.activeElements)
                {
                    if (el is Diode diode) diode.TurnOff();
                }
            }



            gameBoard.DrawAllElements();

            Raylib.EndDrawing();
        }


        Raylib.CloseWindow();
    }
}