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
        float rotation_in_radians = Rotation * (MathF.PI / 180f);

        Vector2 point1 = new Vector2();
        point1.X = (-Size.X/2 * MathF.Cos(rotation_in_radians)) - (Size.Y/2 * MathF.Sin(rotation_in_radians));
        point1.Y = (Size.X/2 * MathF.Sin(rotation_in_radians)) + (-Size.Y/2 * MathF.Cos(rotation_in_radians));

        Vector2 point1_world = new Vector2(point1.X + Position.X, point1.Y + Position.Y);

        Vector2 point2 = new Vector2();
        point2.X = (Size.X/2 * MathF.Cos(rotation_in_radians)) - (Size.Y/2 * MathF.Sin(rotation_in_radians));
        point2.Y = (Size.X/2 * MathF.Sin(rotation_in_radians)) + (-Size.Y/2 * MathF.Cos(rotation_in_radians));

        Vector2 point2_world = new Vector2(point2.X + Position.X, point2.Y + Position.Y);

        Vector2 point3 = new Vector2();
        point3.X = (Size.X/2 * MathF.Cos(rotation_in_radians)) - (Size.Y/2 * MathF.Sin(rotation_in_radians));
        point3.Y = (Size.X/2 * MathF.Sin(rotation_in_radians)) + (Size.Y/2 * MathF.Cos(rotation_in_radians));

        Vector2 point3_world = new Vector2(point3.X + Position.X, point3.Y + Position.Y);

        Vector2 point4 = new Vector2();
        point4.X = (-Size.X/2 * MathF.Cos(rotation_in_radians)) - (Size.Y/2 * MathF.Sin(rotation_in_radians));
        point4.Y = (Size.X/2 * MathF.Sin(rotation_in_radians)) + (Size.Y/2 * MathF.Cos(rotation_in_radians));

        Vector2 point4_world = new Vector2(point4.X + Position.X, point4.Y + Position.Y);

        

        return [point1_world, point2_world, point3_world, point4_world];
    }

}