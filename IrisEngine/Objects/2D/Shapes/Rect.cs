using System.Numerics;
using Raylib_cs;

namespace IrisEngine.GameObjects.DD;

public class Rect : GameObject2D
{

    public Vector2 Size {get; set;}
    public Color RectColor {get; set;}

    public Rect(String name, Vector2 position, float rotation, Vector2 size, Color color) : base(name,position,rotation)
    {
        Size = size;
        RectColor = color;
    }

    public override void Draw() 
    {

        base.Draw();

        Raylib.DrawRectanglePro(new Rectangle(Position.X, Position.Y, Size.X, Size.Y),new Vector2(Size.X/2f,Size.Y/2f), Rotation, RectColor);

        
    }

    public Vector2[] GetCorners()
    {
        
        float radians = Rotation * (MathF.PI / 180f);

        float halfWidth = Size.X / 2f;
        float halfHeight = Size.Y / 2f;

        Vector2[] corners =
        [
            new Vector2(-halfWidth, -halfHeight),
            new Vector2(halfWidth, -halfHeight),
            new Vector2(halfWidth, halfHeight),
            new Vector2(-halfWidth, halfHeight),
        ];

        for (int i = 0; i < corners.Length; i++)
        {
            
            float x = corners[i].X;
            float y = corners[i].Y;

            corners[i] = new Vector2(
                x * MathF.Cos(radians) - y * MathF.Sin(radians),
                x * MathF.Sin(radians) + y * MathF.Cos(radians)
            );

            corners[i] += Position;

        }
        
        return corners;

    }    

}