namespace IrisEngine.GameObjects;
using System.Numerics;

public abstract class GameObject2D : GameObject
{

    public Vector2 Position {get; set;}
    public float Rotation {get; private set;}

    public GameObject2D(string name, Vector2 position, float rotation) : base(name)
    {

        Position = position;
        Rotation = rotation;

    }

    //Sets the rotation
    public void SetRotation(float deg)
    {
        
        Rotation = deg;
        Rotation = (Rotation % 360 + 360) % 360;

    }

    //Rotates the sprite and wraps around
    public void Rotate(float deg)
    {

        Rotation += deg;
        Rotation = (Rotation % 360 + 360) % 360;

    }

}