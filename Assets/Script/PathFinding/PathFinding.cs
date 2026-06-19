using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEditor.TerrainTools;

public static class PathFinding
{
    #region Path Finding
    /// <summary>
    /// This function is used to find the point closest to the input position.
    /// </summary>
    /// <param name="startPos">Input point</param>
    /// <param name="dungeonPathNode">List of pathNodes in dungeon data</param>
    /// <returns></returns>
    public static Vector2 GetClosestPosition(Vector3 startPos, HashSet<Vector2> dungeonPathNode)
    {
        Vector2 closetPos = new Vector2();
        float closetDis = Mathf.Infinity;

        foreach(var node in dungeonPathNode)
        {
            float dist = Vector3.Distance(new Vector3(startPos.x, 0, startPos.z), new Vector3(node.x, 0, node.y));
            if (dist < closetDis)
            {
                closetPos = node;
                closetDis = dist;
            }
        }
        return closetPos;
    }

    /// <summary>
    /// This function is used to find the shortest path from A to B by BFS logic.
    /// </summary>
    /// <param name="A">Starting point</param>
    /// <param name="B">Target point</param>
    /// <param name="dungeonPathNode">List of pathNodes in dungeon data</param>
    /// <returns></returns>
    public static List<Vector2> GetShortestPathBFS(Vector2 A, Vector2 B, HashSet<Vector2> dungeonPathNode)
    {
        //Setup
        Dictionary<Vector2, Vector2> cameFrom = new Dictionary<Vector2, Vector2>();
        Queue<Vector2> q = new Queue<Vector2>();
        List<Vector2> path = new List<Vector2>();

        //Neighbor direction
        Vector2Int[] directions = new Vector2Int[] 
        { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        q.Enqueue(A);
        cameFrom[A] = A;


        while (q.Count > 0)
        {
            //If achieve endPoint, create path
            Vector2 cur = q.Dequeue();
            if(cur == B)
            {
                path = ConstructPath(cameFrom, A, B);
                break;
            }
            foreach (var dir in directions)
            {
                //Take Neighbor
                Vector2 nei = cur + dir;
                //Check neighbor
                if(!cameFrom.ContainsKey(nei) && dungeonPathNode.Contains(nei))
                {
                    cameFrom[nei] = cur;
                    q.Enqueue(nei);
                }

            }
        }
        return path;

    }

    /// <summary>
    /// This function is used to find the shortest path from A to B by A* logic.
    /// </summary>
    /// <param name="A"></param>
    /// <param name="B"></param>
    /// <param name="duneonPathNode"></param>
    /// <returns></returns>
    public static List<Vector2> GetShorestPathAStar(Vector2 A, Vector2 B, HashSet<Vector2> duneonPathNode)
    {
        List<Vector2> path = new List<Vector2>();
        //PriorityQueue
        PriorityQueue<Vector2> Q = new PriorityQueue<Vector2>();
        //CameFrom
        Dictionary<Vector2, Vector2> F = new Dictionary<Vector2, Vector2>();
        //Cost
        Dictionary<Vector2, float> C = new Dictionary<Vector2, float>();
        //Neighbor direction
        Vector2Int[] directions = new Vector2Int[]
        { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        Q.Enqueue(A, 0);
        C[A] = 0;
        
        while(Q.Count > 0)
        {
            var cur = Q.Dequeue();
            //if
            if (cur == B)
            {
                 path = ConstructPath(F, A, B);
                break;
            }

            foreach(var dir in directions)
            {
                //Take nei
                Vector2 nei = cur + dir;
                int newCost = (int)(C[cur] + 1);
                if (duneonPathNode.Contains(nei))
                {
                    if (!C.ContainsKey(nei) || newCost < C[nei])
                    {
                        C[nei] = newCost;
                        F[nei] = cur;
                        Q.Enqueue(nei, newCost + AlgorithmsUtils.GetHeuristic(nei, B));
                    }
                }    
  
            }    
        }    
        return path;
    }

    /// <summary>
    /// This function is used to construct a path, using reverse access with points saved after traversing the path.
    /// </summary>
    /// <param name="cameFrom">List of nearby points after passing through</param>
    /// <param name="A">Starting point</param>
    /// <param name="B">Target point</param>
    /// <returns></returns>
    public static List<Vector2> ConstructPath(Dictionary<Vector2, Vector2> cameFrom, Vector2 A, Vector2 B)
    {
        List<Vector2> path = new List<Vector2>();
        Vector2 current = B;
        while (current != A)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Add(A);
        // The constructed path traces from target to start, so it must be reversed.
        path.Reverse();
        return path;
    }
    #endregion
}
