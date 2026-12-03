using IrisEngine.GameObjects.DD;

namespace IrisEngine.Collisions.DD;

class Collisions2D
{
    
    public static bool CircleToCircle(Circle circleA, Circle circleB)
    {
        float combindedRadius = circleA.Radius + circleB.Radius;
        float distence = (circleA.Position - circleB.Position).Length();

        return distence < combindedRadius;

    }

}