using System.Collections.Generic;
using Raylib_cs;

namespace IrisEngine.Render
{
    
    class Renderer
    {
        
        public static List<Objects.GameObject2D> CurrentRendering = new List<Objects.GameObject2D>();
        public static List<Objects.GameObject2D> ToRender = new List<Objects.GameObject2D>();

        public static void Start()
        {

            Thread renderThread = new(() =>
            {
                Raylib.InitWindow(1280,720,"ReFormer");
                Raylib.SetTargetFPS(60);

                while (!Raylib.WindowShouldClose())
                {

                    float delta = Raylib.GetFrameTime();
                    Raylib.BeginDrawing();
                    Raylib.ClearBackground(Color.Black);

                    Objects.GameObject2D Current;

                    for (int i = 0; i < CurrentRendering.Count; i++)
                    {
                        Current = CurrentRendering[i];

                        if (!Current.ReadyToDelete)
                        {
                            Current.Draw();
                        } else
                        {
                            CurrentRendering.RemoveAt(i);
                            i--;
                        }
                    }

                    Raylib.EndDrawing();

                    CurrentRendering.AddRange(ToRender);
                    ToRender.Clear();

                }

                Raylib.CloseWindow();
            });
            renderThread.IsBackground = true;
            renderThread.Start();

        }

    }

}