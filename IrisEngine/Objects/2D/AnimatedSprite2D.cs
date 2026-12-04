namespace IrisEngine.GameObjects.DD;
using System.Numerics;
using Raylib_cs;
using System.IO;
using System.Collections.Generic;

public class AnimatedSprite2D : GameObject2D
{
    
    public String SpriteSheetPath {get; set;}
    public Texture2D? SpriteSheet;
    
    public int Frame = 0;
    public Dictionary<String, int[]> Animations = new Dictionary<string, int[]> {};
    
    private Rectangle Source = new Rectangle();
    private float animation_timer = 0f;
    private float FrameDuration;
    private int RealFrame;
    public Vector2 GridSize;
    public String CurrentAnimation = "";
    private int[] AnimationFrames = [];

    public AnimatedSprite2D(string name, Vector2 position, float rotation, String sprite_sheet_path, Vector2 grid_size, float target_fps) : base(name,position,rotation)
    {

        SpriteSheetPath = sprite_sheet_path;
        GridSize = grid_size;
        FrameDuration = 1f / target_fps;
    }

    public override void DeltaUpdate(float delta)
    {
        base.DeltaUpdate(delta);
        
        AnimationFrames = Animations[CurrentAnimation];

        animation_timer += delta;

        if (animation_timer >= FrameDuration)
        {
            animation_timer -= FrameDuration;
            
            Frame++;

            if (Frame >= AnimationFrames.Length)
            {
                
                Frame = 0;

            } 

            RealFrame = AnimationFrames[Frame];
            
            int columns = (int)(SpriteSheet!.Value.Width / GridSize.X);

            int column = RealFrame % columns;
            int row = RealFrame/columns;

            Source.X = column * GridSize.X;
            Source.Y = row * GridSize.Y;
            Source.Width = GridSize.X;
            Source.Height = GridSize.Y;
            
        }

    }
    public override void Draw() 
    {
        base.Draw();

        if (SpriteSheet == null)
        {   
            if (File.Exists(SpriteSheetPath)) 
            {
                SpriteSheet = Raylib.LoadTexture(SpriteSheetPath);
            } else
            {
                return;
            }
        }

        Raylib.DrawTexturePro(
            SpriteSheet.Value,
            Source,
            new Rectangle(Position.X, Position.Y, GridSize.X, GridSize.Y),
            new Vector2(GridSize.X / 2f, GridSize.Y / 2f),
            Rotation,
            Color.White
        );


    }

}