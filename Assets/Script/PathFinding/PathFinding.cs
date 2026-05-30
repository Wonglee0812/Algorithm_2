using System.Collections.Generic;
using System.Collections;
    using UnityEngine;
using UnityEditor.TerrainTools;

public static class PathFinding
{

    #region Data Setup
    public static HashSet<Vector2> pathNode = new HashSet<Vector2>();
    public static Vector2 target;
    public static IEnumerator nodeDraw(DungeonData data, RectInt dungeonBound, float animtaionTime)
    {
        DebugDrawingBatcher.Instance.DrawNode(pathNode, Color.cyan);
        for (int x = 0; x < data.grid.GetLength(0); x++)
            for(int y = 0; y < data.grid.GetLength(1); y++)
            {
                if (data.grid[x,y] == 2)
                {
                    Vector2 node = new Vector2(x + dungeonBound.xMin + 0.5f, y + dungeonBound.yMin + 0.5f);
                    pathNode.Add(node);
                    yield return new WaitForSeconds(animtaionTime);
                }
            }    
    }
    #endregion

    #region Path Finding
    public static Vector2 GetClosestPosition(Vector3 input)
    {
        Vector2 closetPos = new Vector2();
        float closetDis = Mathf.Infinity;

        foreach(var node in pathNode)
        {
            if(Vector3.Distance(new Vector3(input.x, 0, input.z), new Vector3(node.x, 0, node.y)) < closetDis)
            {
                closetPos = node;
                closetDis = Vector3.Distance(new Vector3(input.x, 0, input.z), new Vector3(node.x, 0, node.y));
            }
        }
        DebugDrawingBatcher.Instance.DrawSingleNode(target, Color.red);
        return closetPos;
    }

    public static List<Vector2> GetShortestPath(Vector2 start)
    {
        //Setup
        Dictionary<Vector2, Vector2> cameFrom = new Dictionary<Vector2, Vector2>();
        Queue<Vector2> q = new Queue<Vector2>();
        List<Vector2> path = new List<Vector2>();
        Vector2 end;
        end = target;
        //Neighbor direction
        Vector2Int[] directions = new Vector2Int[] 
        { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        q.Enqueue(start);
        cameFrom[start] = start;
        while (q.Count > 0)
        {
            //If achieve endPoint, create path
            Vector2 cur = q.Dequeue();
            if(cur == end)
            {
                path = ConstructPath(cameFrom, start, end);
                break;
            }
            foreach (var dir in directions)
            {
                //Take Neighbor
                Vector2 nei = cur + dir;
                //Check neighbor
                if(!cameFrom.ContainsKey(nei) && pathNode.Contains(nei))
                {
                    cameFrom[nei] = cur;
                    q.Enqueue(nei);
                }

            }
        }
        return path;

    }

    public static List<Vector2> ConstructPath(Dictionary<Vector2, Vector2> cameFrom, Vector2 start, Vector2 end)
    {
        List<Vector2> path = new List<Vector2>();
        Vector2 current = end;
        while (current != start)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Add(start);
        //Đường bị ngược nên đổi chiều
        path.Reverse();
        return path;
    }
    #endregion
}
