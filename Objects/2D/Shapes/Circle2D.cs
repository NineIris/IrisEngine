using System.Drawing;
using System.Numerics;

namespace IrisEngine.Objects;

public class Circle2D : Objects.Shape2D
{
    public float Radius {get; set;}

    public Circle2D(String name, Vector2 position, float rotation, float radius) : base(name,position, rotation)
    {
        Radius = radius;
    }

}