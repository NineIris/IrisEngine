using System.Numerics;
using Raylib_cs;

namespace IrisEngine.Objects;
public class GameObject2D : IrisEngine.Core.GameObject
{
    
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Boolean ReadyToDelete = false;

    public GameObject2D(String name, Vector2 position, float rotation) : base(name) 
    {
        Position = position;
        Rotation = rotation;
    }

    public void Delete()
    {
        ReadyToDelete = true;
    }
    public virtual void Draw()
    {
        return;
    }

}