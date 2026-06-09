using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public static class VisualDrawing
{

    #region Marching Square
    /// <summary>
    /// Marching Square logic use to fill all the wall in dungeon
    /// </summary>
    /// <param name="data"></param>
    /// <param name="animationTime"></param>
    /// <returns></returns>
    public static IEnumerator MarchingSquare(DungeonData data, RectInt dungeonBound, Func<IEnumerator> onStep)
    {
        GameObject environmentContainer = GameObject.Find("Dungeon_Environment_Bound");

        if (environmentContainer != null )
        {
            UnityEngine.GameObject.Destroy(environmentContainer);
        }
        environmentContainer = new GameObject("Dungeon_Environment_Bound");

        for (int x = 0; x < data.grid.GetLength(0) - 1; x++)
        {
            for (int y = 0; y < data.grid.GetLength(1) - 1; y++)
            {
                //Get 4 point to caculate the id for tilemap, with pivot is a left corner of cell and a distance is 1 unit.
                int B_L = data.grid[x, y];
                int B_R = data.grid[x + 1, y];
                int T_L = data.grid[x, y + 1];
                int T_R = data.grid[x + 1, y + 1];

                //Caculate the id for tilemap
                int id = B_R * 1 + T_R * 2 + T_L * 4 + B_L * 8;
                Vector3 pivot = new Vector3(x + dungeonBound.xMin + 1f, 0, y + dungeonBound.yMin + 1f);
                if (id > 0 && id < 15)
                {
                    GraphicDraw(pivot, data, id, environmentContainer);
                    if (onStep != null) yield return onStep.Invoke();

                }
            }
        }
    }
    #endregion

    #region Flood Fill
    /// <summary>
    /// Flood fill logic use to fill all floor in dungeon
    /// </summary>
    /// <param name="data"></param>
    /// <param name="startPoint"></param>
    /// <param name="targetValue">Value on the grid that would be replace</param>
    /// <param name="replacementValue">Value to replace</param>
    public static IEnumerator FloodFill(DungeonData data, Vector2Int startPoint, int targetValue, int replacementValue, RectInt dungeonBound, Func<IEnumerator> onStep)
    {

        GameObject environmentContainer = GameObject.Find("Dungeon_Environment_Floor");
        if (environmentContainer != null)
        {
            UnityEngine.GameObject.Destroy(environmentContainer);
        }
        environmentContainer = new GameObject("Dungeon_Environment_Floor");
        if (targetValue != replacementValue)
        {
            if (data.grid[startPoint.x, startPoint.y] == targetValue)
            {
                //Take width and height
                int width = data.grid.GetLength(0);
                int height = data.grid.GetLength(1);

                Queue<Vector2Int> q = new Queue<Vector2Int>();

                //4 direction to find neighbor
                Vector2Int[] directions = new Vector2Int[]
                {
                    Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
                };
                q.Enqueue(startPoint);
                data.grid[startPoint.x, startPoint.y] = replacementValue;

                Vector3 center = new Vector3(startPoint.x - dungeonBound.xMin + 0.5f, 0, startPoint.y - dungeonBound.yMin + 0.5f);
                GraphicDraw(center, data, 0, environmentContainer);

                int batchCount = 0;
                while (q.Count > 0)
                {
                    Vector2Int cur = q.Dequeue();
                    //Fill current cells
                    foreach (Vector2Int dir in directions)
                    {
                        //Take neighbor
                        Vector2Int nei = cur + dir;
                        //Safe check
                        if (nei.x >= 0 && nei.x < width && nei.y >= 0 && nei.y < height)
                        {
                            //Check neighbor
                            if (data.grid[nei.x, nei.y] == targetValue)
                            {
                                data.grid[nei.x, nei.y] = replacementValue;
                                Vector3 cen = new Vector3(nei.x - dungeonBound.xMin + 0.5f, 0, nei.y - dungeonBound.yMin + 0.5f);
                                GraphicDraw(cen, data, 0, environmentContainer);
                                q.Enqueue(nei);
                                batchCount++;

                                if (batchCount >= 15)
                                {
                                    if (onStep != null) yield return onStep.Invoke();
                                    batchCount = 0;
                                }
                            }
                        }
                    }
                }
                if (onStep != null) yield return onStep.Invoke();
            }
        }
    }
    #endregion

    #region Function
    /// <summary>
    /// Graphic draw
    /// </summary>
    /// <param name="center"></param>
    /// <param name="data"></param>
    /// <param name="id"></param>
    public static void GraphicDraw(Vector3 center, DungeonData data, int id, GameObject environmentContainer)
    {
        if (data.visualData != null && id < data.visualData.Count && data.visualData[id] != null)
        {
            GameObject.Instantiate(data.visualData[id], center, Quaternion.identity, environmentContainer.transform);
        }
        else
        {
            Debug.LogWarning($"Thiếu Asset cho ID: {id} / Missing Asset for ID: {id}");
        }
    }
}

    #endregion
