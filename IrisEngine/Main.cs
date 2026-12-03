using IrisEngine;
using IrisEngine.GameObjects;
using System.Numerics;
public class Name
{
    
    public static void Main()
    {
        
        Sprite2D test = new Sprite2D("Test", new Vector2(1280/2,720/2), 45, "test.png");  

        test.DeltaUpdateScript = (delta) =>
        {
            test.Rotate(15*delta);
        };

        GameThread.PendingUpdates.Add(test);

        GameThread.Start();

        while (true) {}

    }   

}