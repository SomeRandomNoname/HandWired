using System.Linq.Expressions;
using System.Reflection.Metadata;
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

        
        EventProcessor eventProcessor = new EventProcessor();

        Board gameBoard = new Board();

        Diode diode = new Diode(gameBoard);
        gameBoard.AddElement(diode);

        Button button = new Button(gameBoard);
        gameBoard.AddElement(button);

        gameBoard.AddElement(new Wire(gameBoard, button.connectionPoints[0], diode.connectionPoints[0]));
        button.connectionPoints[0].ConnectTo(diode.connectionPoints[1]);
        
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();


            Raylib.ClearBackground(Color.DarkPurple);

            
            eventProcessor.processEvents(gameBoard);


            gameBoard.DrawAllElements();

            Raylib.EndDrawing();
        }


        Raylib.CloseWindow();
    }
}