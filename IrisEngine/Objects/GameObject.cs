namespace IrisEngine.GameObjects;

public abstract class GameObject
{
    
    public string Name { get; set;}
    public bool QueuedForDeletion { get; private set; } = false;

    public Action? UpdateScript {get; set;}
    public Action<float>? DeltaUpdateScript {get; set;}
    public Action? DrawScript {get; set;}

    public GameObject(string name)
    {
        Name = name;
    }

    //Allows the object to be deleted in the next frame
    public void QueueForDeletion()
    {
        QueuedForDeletion = true;
    } 
    
    //put any raylib functions here for drawing sprites etc
    public virtual void Draw() { DrawScript?.Invoke(); }

    //Non delta dependent updates
    public virtual void Update() { UpdateScript?.Invoke(); }

    //Delta dependent updates
    public virtual void DeltaUpdate(float delta) { DeltaUpdateScript?.Invoke(delta); }

}