using IrisEngine.GameObjects.DD;
using System.Numerics;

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

    public static bool RectToRect(Rect rect1, Rect rect2)
    {
        Vector2[] rect1_points = rect1.GetCorners();

        Vector2 rect1_edge1 = rect1_points[1] - rect1_points[0];
        Vector2 rect1_edge2 = rect1_points[2] - rect1_points[1];

        Vector2[] rect2_points = rect2.GetCorners();

        Vector2 rect2_edge1 = rect2_points[1] - rect2_points[0];
        Vector2 rect2_edge2 = rect2_points[2] - rect2_points[1];

        Vector2 rect1_axis1 = new Vector2(-rect1_edge1.Y, rect1_edge1.X);
        Vector2 rect1_axis2 = new Vector2(-rect1_edge2.Y, rect1_edge2.X);

        Vector2 rect2_axis1 = new Vector2(-rect2_edge1.Y, rect2_edge1.X);
        Vector2 rect2_axis2 = new Vector2(-rect2_edge2.Y, rect2_edge2.X);

        float rect1_axis1_projection1 = Vector2.Dot(rect1_points[0], rect1_axis1);
        float rect1_axis1_projection2 = Vector2.Dot(rect1_points[1], rect1_axis1);
        float rect1_axis1_projection3 = Vector2.Dot(rect1_points[2], rect1_axis1);
        float rect1_axis1_projection4 = Vector2.Dot(rect1_points[3], rect1_axis1);

        float rect1_axis2_projection1 = Vector2.Dot(rect1_points[0], rect1_axis2);
        float rect1_axis2_projection2 = Vector2.Dot(rect1_points[1], rect1_axis2);
        float rect1_axis2_projection3 = Vector2.Dot(rect1_points[2], rect1_axis2);
        float rect1_axis2_projection4 = Vector2.Dot(rect1_points[3], rect1_axis2);

        float rect1_axis3_projection1 = Vector2.Dot(rect1_points[0], rect2_axis1);
        float rect1_axis3_projection2 = Vector2.Dot(rect1_points[1], rect2_axis1);
        float rect1_axis3_projection3 = Vector2.Dot(rect1_points[2], rect2_axis1);
        float rect1_axis3_projection4 = Vector2.Dot(rect1_points[3], rect2_axis1);

        float rect1_axis4_projection1 = Vector2.Dot(rect1_points[0], rect2_axis2);
        float rect1_axis4_projection2 = Vector2.Dot(rect1_points[1], rect2_axis2);
        float rect1_axis4_projection3 = Vector2.Dot(rect1_points[2], rect2_axis2);
        float rect1_axis4_projection4 = Vector2.Dot(rect1_points[3], rect2_axis2);


        float rect2_axis1_projection1 = Vector2.Dot(rect2_points[0], rect2_axis1);
        float rect2_axis1_projection2 = Vector2.Dot(rect2_points[1], rect2_axis1);
        float rect2_axis1_projection3 = Vector2.Dot(rect2_points[2], rect2_axis1);
        float rect2_axis1_projection4 = Vector2.Dot(rect2_points[3], rect2_axis1);
        
        float rect2_axis2_projection1 = Vector2.Dot(rect2_points[0], rect2_axis2);
        float rect2_axis2_projection2 = Vector2.Dot(rect2_points[1], rect2_axis2);
        float rect2_axis2_projection3 = Vector2.Dot(rect2_points[2], rect2_axis2);
        float rect2_axis2_projection4 = Vector2.Dot(rect2_points[3], rect2_axis2);

        float rect2_axis3_projection1 = Vector2.Dot(rect2_points[0], rect1_axis1);
        float rect2_axis3_projection2 = Vector2.Dot(rect2_points[1], rect1_axis1);
        float rect2_axis3_projection3 = Vector2.Dot(rect2_points[2], rect1_axis1);
        float rect2_axis3_projection4 = Vector2.Dot(rect2_points[3], rect1_axis1);
        
        float rect2_axis4_projection1 = Vector2.Dot(rect2_points[0], rect1_axis2);
        float rect2_axis4_projection2 = Vector2.Dot(rect2_points[1], rect1_axis2);
        float rect2_axis4_projection3 = Vector2.Dot(rect2_points[2], rect1_axis2);
        float rect2_axis4_projection4 = Vector2.Dot(rect2_points[3], rect1_axis2);

        float group1_min = MathF.Min(MathF.Min(rect1_axis1_projection1,rect1_axis1_projection2), MathF.Min(rect1_axis1_projection3,rect1_axis1_projection4));
        float group2_min = MathF.Min(MathF.Min(rect1_axis2_projection1,rect1_axis2_projection2), MathF.Min(rect1_axis2_projection3,rect1_axis2_projection4));
        float group3_min = MathF.Min(MathF.Min(rect1_axis3_projection1,rect1_axis3_projection2), MathF.Min(rect1_axis3_projection3,rect1_axis3_projection4));
        float group4_min = MathF.Min(MathF.Min(rect1_axis4_projection1,rect1_axis4_projection2), MathF.Min(rect1_axis4_projection3,rect1_axis4_projection4));
        float group5_min = MathF.Min(MathF.Min(rect2_axis1_projection1,rect2_axis1_projection2), MathF.Min(rect2_axis1_projection3,rect2_axis1_projection4));
        float group6_min = MathF.Min(MathF.Min(rect2_axis2_projection1,rect2_axis2_projection2), MathF.Min(rect2_axis2_projection3,rect2_axis2_projection4));
        float group7_min = MathF.Min(MathF.Min(rect2_axis3_projection1,rect2_axis3_projection2), MathF.Min(rect2_axis3_projection3,rect2_axis3_projection4));
        float group8_min = MathF.Min(MathF.Min(rect2_axis4_projection1,rect2_axis4_projection2), MathF.Min(rect2_axis4_projection3,rect2_axis4_projection4));

        float group1_max = MathF.Max(MathF.Max(rect1_axis1_projection1,rect1_axis1_projection2), MathF.Max(rect1_axis1_projection3,rect1_axis1_projection4));
        float group2_max = MathF.Max(MathF.Max(rect1_axis2_projection1,rect1_axis2_projection2), MathF.Max(rect1_axis2_projection3,rect1_axis2_projection4));
        float group3_max = MathF.Max(MathF.Max(rect1_axis3_projection1,rect1_axis3_projection2), MathF.Max(rect1_axis3_projection3,rect1_axis3_projection4));
        float group4_max = MathF.Max(MathF.Max(rect1_axis4_projection1,rect1_axis4_projection2), MathF.Max(rect1_axis4_projection3,rect1_axis4_projection4));
        float group5_max = MathF.Max(MathF.Max(rect2_axis1_projection1,rect2_axis1_projection2), MathF.Max(rect2_axis1_projection3,rect2_axis1_projection4));
        float group6_max = MathF.Max(MathF.Max(rect2_axis2_projection1,rect2_axis2_projection2), MathF.Max(rect2_axis2_projection3,rect2_axis2_projection4));
        float group7_max = MathF.Max(MathF.Max(rect2_axis3_projection1,rect2_axis3_projection2), MathF.Max(rect2_axis3_projection3,rect2_axis3_projection4));
        float group8_max = MathF.Max(MathF.Max(rect2_axis4_projection1,rect2_axis4_projection2), MathF.Max(rect2_axis4_projection3,rect2_axis4_projection4));

        if (group1_max < group7_min || group7_max < group1_min)
        {
            return false;
        }

        if (group2_max < group8_min || group8_max < group2_min)
        {
            return false;
        }
        
        if (group3_max < group5_min || group5_max < group3_min)
        {
            return false;
        }
        
        if (group4_max < group6_min || group6_max < group4_min)
        {
            return false;
        }  

        return true;

    }

}