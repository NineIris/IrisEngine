using System.Numerics;
using Raylib_cs;

namespace IrisEngine.GameObjects.DD;

public class Circle : GameObject2D
{

    public float Radius {get; set;}
    public Color CircleColor {get; set;}

    public Circle(String name, Vector2 position, float rotation, float radius, Color color) : base(name,position,rotation)
    {
        Radius = radius;
        CircleColor = color;
    }

    public override void Draw()
    {

        base.Draw();

        Raylib.DrawCircle((int) Position.X, (int) Position.Y, Radius, CircleColor);

        
    }

}