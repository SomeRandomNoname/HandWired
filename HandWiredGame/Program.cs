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

        gameBoard.AddElement(new Diode());
        // gameBoard.AddElement(new Diode());

        // gameBoard.AddElement(new Button());

        // gameBoard.AddElement(new Transistor());
        // gameBoard.AddElement(new Transistor());

        // gameBoard.AddElement(new Switch());
        // gameBoard.AddElement(new Switch());

        // gameBoard.AddElement(new Invertor());
        // gameBoard.AddElement(new Invertor());
        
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