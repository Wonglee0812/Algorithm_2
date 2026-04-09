using UnityEngine;

public static class VisualDrawing
{
    public static void DrawVisual(ProceduralGeneratorLogic.DungeonData data, GameObject wallPrefabs, GameObject floorPrefabs)
    {
        foreach (var w in data.walls)
        {
            float centerX = w.x + w.width / 2f;
            float centerY = w.y + w.height / 2f;
            Object.Instantiate(wallPrefabs, new Vector3(w.center.x, 1, w.center.y), Quaternion.identity);
        }
        foreach (var r in data.rooms)
        {
            for(int x = r.xMin; x < r.xMax; x++)
                for(int y = r.yMin; y < r.yMax; y++)
                {
                    Object.Instantiate(floorPrefabs, new Vector3(x, 0, y), Quaternion.identity);
                }

        }

    }
}
