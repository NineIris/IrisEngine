using System.Collections.Generic;
using Raylib_cs;

namespace IrisEngine;

class GameThread
{
    
    private static List<GameObjects.GameObject> UpdateQueue = new List<GameObjects.GameObject>();
    public static List<GameObjects.GameObject> PendingUpdates = new List<GameObjects.GameObject>();

    public static void Start()
    {

        Logger.Log("Game thread starting...");
        
        //The main thread for the game loop
        Thread GameThread = new(() =>
        {
            
            //Creates window and sets FPS
            
            Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);

            Raylib.InitWindow(1280,720,"IrisEngine");
            Raylib.SetTargetFPS(60);

            //Loop until the window is closed
            while (!Raylib.WindowShouldClose())
            {

                //Get delta for later use
                float delta = Raylib.GetFrameTime();

                //Clear screen and start frame buffer
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);

                //Itterates though the update queue running all functions tied to the game object
                for (int i = 0; i < UpdateQueue.Count; i++)
                {

                    GameObjects.GameObject obj = UpdateQueue[i];

                    //Check if queued for deleted if it is remove it remove 1 from the itteration count and skip the rest of the code.
                    if (obj.QueuedForDeletion)
                    {

                        UpdateQueue.RemoveAt(i);
                        i--;
                        continue;

                    }
                    
                    obj.Draw();
                    obj.Update();
                    obj.DeltaUpdate(delta);

                }


                //Pushes frame buffer and adds the pending objects to the update queue then clearing the pending list.
                Raylib.EndDrawing();
                UpdateQueue.AddRange(PendingUpdates);
                PendingUpdates.Clear();

            }

            Logger.Log("Thread ended.");

        });

        //Starts the thread
        GameThread.IsBackground = true;
        GameThread.Start();

    }

}