        using Raylib_cs;
        using System.Numerics;

        namespace IrisEngine.Core;
            
            class Program
            {

                static async Task Main(String[] args)
                {
                    
                    Objects.Sprite ColorTest = new Objects.Sprite("ColorTest",new Vector2(0,0),0,"test.png");
                    Render.Renderer.ToRender.Add(ColorTest);

                    Render.Renderer.Start();

                    while (true) {}

                }

            }

public abstract class GameObject
{
    
    public string Name { get; set; }

    public GameObject(string name)
    {
        Name = name;
    }

}