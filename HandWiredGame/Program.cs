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
        UserUI userUI = new UserUI();
        userUI.activateElement(userUI.UIElements[0]);

        Diode diode = new Diode();
        gameBoard.AddElement(diode);

        Button button = new Button();
        gameBoard.AddElement(button);

        Transistor transistor = new Transistor();
        gameBoard.AddElement(transistor);

        Switch sw = new Switch();
        gameBoard.AddElement(sw);
        
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();


            Raylib.ClearBackground(Color.DarkPurple);

            
            eventProcessor.processEvents(gameBoard, userUI);


            gameBoard.DrawAllElements();

            Raylib.EndDrawing();
        }


        Raylib.CloseWindow();
    }
}