using IrisEngine;
using IrisEngine.Collisions.DD;
using IrisEngine.GameObjects.DD;
using Raylib_cs;
using System.Numerics;

public class Name
{
    
    public static void Main()
    {
        
        AnimatedSprite2D test = new AnimatedSprite2D("test", new Vector2(1280/2,720/2),0,"RGB.png",new Vector2(16,16),1);
        test.Animations.Add("Main",[0,1,2]);
        test.CurrentAnimation = "Main";

        GameThread.PendingUpdates.Add(test);

        GameThread.Start();

        while (true) {}

    }   

}