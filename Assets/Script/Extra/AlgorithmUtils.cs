using System.Collections.Generic;
using UnityEngine;

public static class AlgorithmsUtils
{
    /// <summary>
    /// Checks if two RectInt areas intersect or overlap each other.
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static bool Intersects(RectInt a, RectInt b)
    {
        return a.xMin < b.xMax &&
               a.xMax > b.xMin &&
               a.yMin < b.yMax &&
               a.yMax > b.yMin;
    }

    /// <summary>
    /// Calculates and returns the overlapping area (intersection) between two RectInts.
    /// Returns an empty RectInt if they do not intersect.
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static RectInt Intersect(RectInt a, RectInt b)
    {
        int x = Mathf.Max(a.xMin, b.xMin);
        int y = Mathf.Max(a.yMin, b.yMin);
        int width = Mathf.Min(a.xMax, b.xMax) - x;
        int height = Mathf.Min(a.yMax, b.yMax) - y;

        if (width <= 0 || height <= 0)
        {
            return new RectInt(); //return null
        }
        else
        {
            return new RectInt(x, y, width, height);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="A"></param>
    /// <param name="B"></param>
    /// <returns></returns>
    public static float GetHeuristic(Vector2 A, Vector2 B)
    {
        //Formula Manhattan Distance H = |x1 - x2| + |y1 - y2|

        float H = Mathf.Abs(A.x - B.x) + Mathf.Abs(A.y - B.y);
        return H;
    }
}

