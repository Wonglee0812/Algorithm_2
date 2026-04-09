using UnityEngine;

public static class DebugDrawingBatcher
{
    public static void DrawBatcher(RectInt room, Color color)
    {
        // Tính toán 4 góc dựa trên RectInt (Calculate 4 pivots)
        // Lưu ý: RectInt dùng xMin/yMin cho góc dưới trái và xMax/yMax cho góc trên phải
        Vector3 bottomLeft = new Vector3(room.xMin, 0, room.yMin);
        Vector3 bottomRight = new Vector3(room.xMax, 0, room.yMin);
        Vector3 topRight = new Vector3(room.xMax, 0, room.yMax);
        Vector3 topLeft = new Vector3(room.xMin, 0, room.yMax);

        // Vẽ các đường nối (Draw Lines)
        Debug.DrawLine(bottomLeft, bottomRight, color, 100);
        Debug.DrawLine(bottomRight, topRight, color, 100);
        Debug.DrawLine(topRight, topLeft, color, 100);
        Debug.DrawLine(topLeft, bottomLeft, color, 100);
    }
}