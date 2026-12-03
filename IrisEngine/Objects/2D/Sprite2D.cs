namespace IrisEngine.GameObjects;
using System.Numerics;
using Raylib_cs;
using System.IO;

public class Sprite2D : GameObject2D
{
    
    public String TexturePath {get; set;}
    public Texture2D? Texture;

    public Sprite2D(string name, Vector2 position, float rotation, String texture_path) : base(name,position,rotation)
    {

        TexturePath = texture_path;

    }

    public override void Draw()
    {
        
        if (Texture == null)
        {   
            if (File.Exists(TexturePath)) 
            {
                Texture = Raylib.LoadTexture(TexturePath);
            } else
            {
                return;
            }
        }

        Raylib.DrawTexturePro(
            Texture.Value,
            new Rectangle(0, 0, Texture.Value.Width, Texture.Value.Height),
            new Rectangle(Position.X, Position.Y, Texture.Value.Width, Texture.Value.Height),
            new Vector2(Texture.Value.Width / 2f, Texture.Value.Height / 2f),
            Rotation,
            Color.White
        );

        DrawScript?.Invoke();

    }


}