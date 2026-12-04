using IrisEngine;
using IrisEngine.Collisions.DD;
using IrisEngine.GameObjects.DD;
using Raylib_cs;
using System.Numerics;

public class Name
{
    
    public static void Main()
    {
        
        Circle test = new Circle("test", new Vector2(1280/2,720/2),0,100,Color.Black);
        Rect test2 = new Rect("test",new Vector2(1280/2,720/2), 45, new Vector2(200,200), Color.Black);

        test.DeltaUpdateScript = delta =>
        {
          test.Position.X = Raylib.GetMouseX();
          test.Position.Y = Raylib.GetMouseY();
          Logger.Log($"Touching: {Collisions2D.RectToCircle(test2,test)}");
        };

        GameThread.PendingUpdates.Add(test);
        GameThread.PendingUpdates.Add(test2);

        GameThread.Start();

        while (true) {}

    }   

}