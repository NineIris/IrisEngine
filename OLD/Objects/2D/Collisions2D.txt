using System.Drawing;
using System.Numerics;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;

namespace IrisEngine.Collisions;

class Collisions2D
{
    
    public static bool CircleToCircle(IrisEngine.Objects.Circle2D circleA, IrisEngine.Objects.Circle2D circleB )
    {
        float combined_radius = circleA.Radius + circleB.Radius;
        float distence = (circleA.Position - circleB.Position).Length();

        if (distence > combined_radius)
        {
            return false;
        } else
        {
            return true;
        }
    }

    public static bool RectToCircle(IrisEngine.Objects.Rectangle2D rect, IrisEngine.Objects.Circle2D circle)
    {
        float rect_left = (rect.Position.X - (rect.Size.X/2));
        float rect_right = (rect.Position.X + (rect.Size.X/2));
        float rect_up = (rect.Position.Y - (rect.Size.Y/2));
        float rect_down = (rect.Position.Y + (rect.Size.Y/2));

        float closest_x = Math.Clamp(circle.Position.X, rect_left, rect_right);
        float closest_y = Math.Clamp(circle.Position.Y, rect_up, rect_down);

        float distence = MathF.Sqrt(
            MathF.Pow(circle.Position.X - closest_x, 2) + MathF.Pow(circle.Position.Y - closest_y, 2)
        );

        if (distence <= circle.Radius)
        {
            return true;
        } else
        {
            return false;
        }

    }

    public static bool RectToRect(IrisEngine.Objects.Rectangle2D rect1, IrisEngine.Objects.Rectangle2D rect2)
    {
        Vector2[] rect1_points = rect1.getCorners();

        Vector2 rect1_edge1 = rect1_points[1] - rect1_points[0];
        Vector2 rect1_edge2 = rect1_points[2] - rect1_points[1];

        Vector2[] rect2_points = rect2.getCorners();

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
        
        if (group3_max < group5_min || group3_max < group5_min)
        {
            return false;
        }
        
        if (group4_max < group6_min || group4_max < group6_min)
        {
            return false;
        }  

        return true;

    }

}