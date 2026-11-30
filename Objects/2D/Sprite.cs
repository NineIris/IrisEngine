using System.Numerics;
using Raylib_cs;

namespace IrisEngine.Objects;
public class Sprite : GameObject2D
{
    
    public Texture2D? Texture;
    public String TexturePath {get; set;}

    public Sprite(String name, Vector2 position, float rotation, String texturepath) : base(name, position, rotation) 
    {
        TexturePath = texturepath;
    }

    public override void Draw()
    {
        if (!ReadyToDelete)
        {
            
            if (Texture == null)
            {
                Texture = Raylib.LoadTexture(TexturePath);
            }
            Raylib.DrawTexture(Texture.Value, (int) Position.X-(Texture.Value.Width/2), (int) Position.Y-(Texture.Value.Height/2), Color.White);

        } else
        {
            if (Texture != null)
            {
                Raylib.UnloadTexture(Texture.Value);
            }
        }
    }

}