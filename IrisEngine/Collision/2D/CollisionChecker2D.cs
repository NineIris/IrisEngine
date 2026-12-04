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

    public static bool RectToCircle(Rect rect, Circle circle)
    {

        float radians = -rect.Rotation * (MathF.PI / 180f);

        float relitive_circle_x = circle.Position.X - rect.Position.X;
        float relitive_circle_y = circle.Position.Y - rect.Position.Y;

        float local_circle_x = relitive_circle_x * MathF.Cos(radians) - relitive_circle_y * MathF.Sin(radians);
        float local_circle_y = relitive_circle_x * MathF.Sin(radians) + relitive_circle_y * MathF.Cos(radians);


        float half_rect_width = rect.Size.X / 2;
        float half_rect_height = rect.Size.Y / 2;

        float rect_left = -half_rect_width;
        float rect_right = half_rect_width;
        float rect_up = -half_rect_height;
        float rect_down = half_rect_height;

        float closest_x = Math.Clamp(local_circle_x, rect_left, rect_right);
        float closest_y = Math.Clamp(local_circle_y, rect_up, rect_down);

        float distence_x = local_circle_x - closest_x;
        float distence_y = local_circle_y - closest_y;

        float distence_squared = distence_x * distence_x + distence_y * distence_y;

        return distence_squared <= circle.Radius * circle.Radius;

    }

        public static bool RectToCircle(Circle circle, Rect rect)
    {

        float radians = -rect.Rotation * (MathF.PI / 180f);

        float relitive_circle_x = circle.Position.X - rect.Position.X;
        float relitive_circle_y = circle.Position.Y - rect.Position.Y;

        float local_circle_x = relitive_circle_x * MathF.Cos(radians) - relitive_circle_y * MathF.Sin(radians);
        float local_circle_y = relitive_circle_x * MathF.Sin(radians) + relitive_circle_y * MathF.Cos(radians);


        float half_rect_width = rect.Size.X / 2;
        float half_rect_height = rect.Size.Y / 2;

        float rect_left = -half_rect_width;
        float rect_right = half_rect_width;
        float rect_up = -half_rect_height;
        float rect_down = half_rect_height;

        float closest_x = Math.Clamp(local_circle_x, rect_left, rect_right);
        float closest_y = Math.Clamp(local_circle_y, rect_up, rect_down);

        float distence_x = local_circle_x - closest_x;
        float distence_y = local_circle_y - closest_y;

        float distence_squared = distence_x * distence_x + distence_y * distence_y;

        return distence_squared <= circle.Radius * circle.Radius;

    }


}