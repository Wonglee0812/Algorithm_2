using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using NaughtyAttributes;
using Unity.Jobs;
using UnityEngine.UIElements;
using System.ComponentModel.Design;
using UnityEditor;
using UnityEditor.Search;
using UnityEditor.TerrainTools;
using Unity.VisualScripting;
using System;

/// <summary>
/// Core logic class handling all mathematical generation steps for the dungeon.
/// </summary>
public static class ProceduralGeneratorLogic
{
    #region 1. Space Partitioning(BSP)
    /// <summary>
    /// Initializes the Binary Space Partitioning (BSP) algorithm to split the main bound into smaller rooms.
    /// </summary>
    /// <param name="rooms"></param>
    /// <param name="minWidth"></param>
    /// <param name="minHeight"></param>
    /// <param name="wallThick"></param>
    /// <param name="data"></param>
    /// <param name="animationTime"></param>
    /// <param name="onStep"></param>
    /// <returns></returns>
    public static IEnumerator BSP(List<RectInt> rooms, int minWidth, int minHeight, int wallThick, DungeonData data, Func<IEnumerator> onStep)
    {
        //Take the biggest room
        RectInt curRoom = rooms[0];
        data.rooms.Clear();
        data.pendingZones.Add(curRoom);

        //Call recursion
        yield return BSP_Recursion(curRoom, minWidth, minHeight, wallThick, data, onStep);

    }

    /// <summary>
    /// Recursive function to continuously slice rooms until they hit the minimum size thresholds.
    /// </summary>
    /// <param name="room"></param>
    /// <param name="minWidth"></param>
    /// <param name="minHeight"></param>
    /// <param name="wallThick"></param>
    /// <param name="data"></param>
    /// <param name="animationTime"></param>
    /// <param name="onStep"></param>
    /// <returns></returns>
    public static IEnumerator BSP_Recursion(RectInt room, int minWidth, int minHeight, int wallThick, DungeonData data, Func<IEnumerator> onStep)
    {
        data.pendingZones.Remove(room);
        //Check is it enough space to continute to split
        if (room.width >= minWidth * 2 || room.height >= minHeight * 2)
        {
            RectInt room_1 = new RectInt();
            RectInt room_2 = new RectInt();
            //Determine split direction base on the current zone's size
            if (room.width >= room.height)
            {
                if (room.width >= minWidth * 2)
                {
                    //Cắt dọc/Vertical
                    (room_1, room_2) = SplitVertical(minWidth, wallThick, room);
                }
                else
                {
                    //Cắt ngang/Horizontal
                    (room_1, room_2) = SplitHorizontal(minHeight, wallThick, room);
                }
            }
            else
            {
                if (room.height >= minHeight * 2)
                {
                    //Cắt ngang/Horizontal
                    (room_1, room_2) = SplitHorizontal(minHeight, wallThick, room);
                }
                else
                {
                    //Cắt dọc/Vertical
                    (room_1, room_2) = SplitVertical(minWidth, wallThick, room);

                }
            }
            data.pendingZones.Add(room_1);
            data.pendingZones.Add(room_2);

            if (onStep != null) yield return onStep.Invoke();

            //Calculate the area of the 2 newly cut pieces and sort by area descending
            List<RectInt> sortRoom = new List<RectInt>() {room_1, room_2 };
            sortRoom.Sort((a, b) => (b.width * b.height).CompareTo(a.width * a.height));
            foreach(var r in sortRoom)
            {
                yield return BSP_Recursion(r, minWidth, minHeight, wallThick, data, onStep);
            }
        }
        else
        {
            // Minimum size reached, officially register as a room
            data.rooms.Add(room);
            if(onStep != null) yield return onStep.Invoke();
        }    
    }
    #endregion

    #region 2. Graph
    /// <summary>
    /// Initializes the graph structure using the generated rooms as nodes.
    /// </summary>
    /// <param name="data"></param>
    public static IEnumerator GraphCreate(DungeonData data, Func<IEnumerator> onStep)
    {
        data.graph.RemoveGraph();
        for(int i = 0; i < data.rooms.Count; i++)
        {
            data.graph.AddNode(data.rooms[i]);
        }
        if (onStep != null) yield return onStep.Invoke();
    }
    #endregion

    #region 3. BFS Function
    /// <summary>
    /// The function use to check is the dungeon fully access, return bool
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static bool GraphBFS(DungeonData data)
    {
        var allNodes = data.graph.GetGraph();
        if (allNodes.Count <= 1) return true;

        Queue<RectInt> q = new Queue<RectInt>();
        HashSet<RectInt> visited = new HashSet<RectInt>();
        q.Enqueue(allNodes[0]);
        visited.Add(allNodes[0]);

        while (q.Count > 0)
        {
            RectInt cur = q.Dequeue();
            foreach(var nei in data.graph.GetNeighbors(cur))
            {
                if(!visited.Contains(nei))
                {
                    visited.Add(nei);
                    q.Enqueue(nei);
                }   
            }    
        }    
        return visited.Count == allNodes.Count;
    }

    /// <summary>
    /// The function use to find the shortest path connecting to all rooms in the dungeon, keeping the number of door the fewest
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static List<RectInt> BFSSpanningTree(DungeonData data)
    {
        //Using BFS to find the shorest way, logic is stay at a room, find the first neighbor is door, then use this door to find the second rooms and check in visited, the difference between it and causual BFS is process that will longer
        List<RectInt> doorToRemove = new List<RectInt>();
        List<RectInt> doorToKeep = new List<RectInt>();
        RectInt startRoom = data.rooms[0];

        Queue<RectInt> q = new Queue<RectInt>();
        HashSet<RectInt> visited = new HashSet<RectInt>();

        q.Enqueue(startRoom);
        visited.Add(startRoom);
        while (q.Count > 0)
        {
            RectInt cur = q.Dequeue();
            foreach (var door in data.graph.GetNeighbors(cur))
            {
                var neiRoom = data.graph.GetNeighbors(door);
                //Check next room
                foreach (var r in neiRoom)
                {
                    //Ignore room stayed
                    if (r == cur) continue;

                    if (!visited.Contains(r))
                    {
                        //if the next room !visited
                        doorToKeep.Add(door);
                        visited.Add(r);
                        q.Enqueue(r);
                    }
                }
            }
        }
        foreach (var d in data.doors)
        {
            if (!doorToKeep.Contains(d))
            {
                doorToRemove.Add(d);
            }
        }
        return doorToRemove;
    }
    #endregion

    #region 4. Grid
    /// <summary>
    /// This function use to carve a grid from dungeon data, with value 1 is wall and 0 is nothing
    /// </summary>
    /// <param name="data"></param>
    /// <param name="dungeonBound"></param>
    public static IEnumerator GridCreate(DungeonData data, RectInt dungeonBound, Func<IEnumerator> onStep)
    {
        //setup the grid by the dungeon size
        data.grid = new int[dungeonBound.width, dungeonBound.height];

        //Fill all the grid with 1
        for(int x = 0; x < data.grid.GetLength(0); x++)
            for(int y = 0; y < data.grid.GetLength(1); y++)
            {
                data.grid[x, y] = 1;
            }

        //Carve the floor on the grid with 0
        foreach (var r in data.rooms)
        {
            for (int x = r.xMin; x <= r.xMax - 1; x++)
                for (int y = r.yMin; y <= r.yMax - 1; y++)
                {
                    //Coordinate Normalization 
                    data.grid[x - dungeonBound.xMin, y - dungeonBound.yMin] = 0;
                }
        }

        foreach (var w in data.walls)
        {
            for (int x = w.xMin; x <= w.xMax - 1; x++)
                for (int y = w.yMin; y <= w.yMax - 1; y++)
                {
                    data.grid[x - dungeonBound.xMin, y - dungeonBound.yMin] = 1;
                }
        }

        for (int x = 0; x < data.grid.GetLength(0) - 1; x++)
        {
            data.grid[x, 0] = 1; // Cạnh dưới
            data.grid[x, data.grid.GetLength(1) - 1] = 1; // Cạnh trên
        }
        for (int y = 0; y < data.grid.GetLength(1) - 1; y++)
        {
            data.grid[0, y] = 1; // Cạnh trái
            data.grid[data.grid.GetLength(0) - 1, y] = 1; // Cạnh phải
        }

        //Carve the door on thẻ grid into 0, the cells of door become to floor
        foreach (var d in data.doors)
        {
            for (int x = d.xMin; x < d.xMax; x++)
                for (int y = d.yMin; y < d.yMax; y++)
                {
                    data.grid[x - dungeonBound.xMin, y - dungeonBound.yMin] = 0;
                }
        }
        if (onStep != null) yield return onStep.Invoke();
    }
    #endregion

    #region 5. Path Finding
    /// <summary>
    /// This function is used to initialize pathfinding nodes based on the dungeon's grid data.
    /// </summary>
    /// <param name="data">Dungeon data</param>
    /// <param name="dungeonBound">Bound of dungeon</param>
    public static IEnumerator GeneratePathNode(DungeonData data, RectInt dungeonBound, Func<IEnumerator> onStep)
    {
        data.pathNodes = new HashSet<Vector2>();
        for (int x = 0; x < data.grid.GetLength(0); x++)
            for(int y = 0; y < data.grid.GetLength(1); y++)
            {
                if (data.grid[x,y] == 2 || data.grid[x, y] == 0)
                {
                    Vector2 node = new Vector2(x + dungeonBound.xMin + 0.5f, y + dungeonBound.yMin + 0.5f);
                    data.pathNodes.Add(node);
                }    
            }

        if (onStep != null) yield return onStep.Invoke();
    }
    #endregion


    //Các function được sử dụng 
    #region 6. External Function
    /// <summary>
    /// Cắt dọc, Split Vertical, theo logic BSP nên luôn nhận vào 1 giá trị lvà trả ra 2 giá trị, dùng tuple để trả giá trị
    /// </summary>
    /// <param name="minWidth"> </param>
    /// <param name="wallThick"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    public static (RectInt, RectInt) SplitVertical(int minWidth, int wallThick, RectInt input)//Dùng tuple để trả về 2 giá trị cùng lúc
    {
        int xSplit = UnityEngine.Random.Range(minWidth, input.width - minWidth);
        RectInt room = new RectInt(input.xMin, input.yMin, xSplit, input.height);
        RectInt remain = new RectInt(room.xMax - wallThick, input.yMin, input.xMax - (room.xMax - wallThick), input.height);

        return (room, remain);
    }

    /// <summary>
    /// Cắt ngang, Split horizontal,theo logic BSP nên luôn nhận vào 1 giá trị lvà trả ra 2 giá trị, dùng tuple để trả giá trị.
    /// </summary>
    /// <param name="Height"></param>
    /// <param name="wallThick"></param>
    /// <param name="list"></param>
    /// <param name="remainer"></param>
    /// <returns></returns>
    public static (RectInt, RectInt) SplitHorizontal(int Height, int wallThick, RectInt remainer)//Dùng tuple để trả về 2 giá trị cùng lúc
    {
        int ySplit = UnityEngine.Random.Range(Height, remainer.height - Height);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, remainer.width, ySplit);
        RectInt remain = new RectInt(remainer.xMin, room.yMax - wallThick, remainer.width, remainer.yMax - (room.yMax - wallThick));
        return (room, remain);
    }

    /// <summary>
    /// Use to spliting doors, wall and use these data to update the graph.
    /// </summary>
    /// <param name="data"></param>
    public static IEnumerator DoornWallSpliting(DungeonData data, Func<IEnumerator> onStep)
    {
        data.doors.Clear();
        //Tuple list to save the pending connection 
        List<(RectInt a, RectInt b, RectInt door)> pendingConnect = new List<(RectInt, RectInt, RectInt)> ();

        //Pharse 1, splitting door
        for (int i = 0; i < data.rooms.Count; i++)
        {
            for (int j = i + 1; j< data.rooms.Count; j++)
            {
                RectInt r = data.rooms[i];
                RectInt nei = data.rooms[j];
                if (AlgorithmsUtils.Intersects(r, nei) && r != nei)
                {
                    RectInt overLap = AlgorithmsUtils.Intersect(r, nei);

                    data.walls.Add(overLap);

                    if (overLap.size.x > 5 || overLap.size.y > 5)
                    {
                        if(overLap.width > 1)
                        {
                            //Add door to the data
                            RectInt door = new RectInt((overLap.xMin + (overLap.width / 2)) - 1, overLap.yMin + (overLap.height / 2), 3, 1);
                            data.doors.Add(door);

                            //Connect the edge from 2 room tight to this door
                            pendingConnect.Add((r, nei, door));
                            if (onStep != null) yield return onStep.Invoke();
                        }
                        else
                        {
                            //Add door to the data
                            RectInt door = new RectInt((overLap.xMin + (overLap.width / 2)) , (overLap.yMin + (overLap.height / 2)) - 1, 1, 3);
                            data.doors.Add(door);

                            //Connect the edge from 2 room tight to this door
                            pendingConnect.Add((r, nei, door));
                            if (onStep != null) yield return onStep.Invoke();
                        }


                    }
                }

            }    
        }    

        //Pharse 2, graph update
        foreach(var g in pendingConnect)
        {
            data.graph.AddNode(g.door);
            data.graph.AddEdge(g.a, g.door);
            data.graph.AddEdge(g.b, g.door);
            if (onStep != null) yield return onStep.Invoke();
        }    
    }

    /// <summary>
    /// Use to cut off the smallest room and check by BFS method to ensure that the dungeon is fully access 
    /// </summary>
    public static IEnumerator CutOffTheRoom(DungeonData data, float percen, Func<IEnumerator> onStep)
    {
        if (data.rooms.Count < 5)
            yield return null;

        //Sort the room from smallest to largest
        List<RectInt> sortedRooms = new List<RectInt>(data.rooms);

        sortedRooms.Sort((a, b) => (a.width * a.height).CompareTo(b.width * b.height));
        int numToRemove = Mathf.CeilToInt(data.rooms.Count * (percen < 1 ? percen : 0.9f));
        int removeCounted = 0;

        foreach (RectInt roomToRemove in sortedRooms)
        {
            if (removeCounted >= numToRemove) break;
            //Cannot use RemoveRoom function becasue if use it, when the BFS check return false and have to restore the data, the neighbor data will not exist to use
            //Find doors connecting to this room
            List<RectInt> connectedDoor = new List<RectInt>(data.graph.GetNeighbors(roomToRemove));
            //Remove on the graph to check
            data.graph.RemoveNode(roomToRemove);
            //BFS check
            if (GraphBFS(data))
            {
                //Safe, continue to remove
                data.graph.AddNode(roomToRemove);
                foreach (var d in connectedDoor) data.graph.AddEdge(roomToRemove, d);

                RemoveRoom(roomToRemove, data);
                if (onStep != null) yield return onStep.Invoke();

                //Other way
                {
                    //data.rooms.RemoveAt(i);
                    //RemoveRoom(roomToRemove, data);
                    //foreach (var d in connectedDoor)
                    //{
                    //    if (data.graph.GetNeighbors(d).Count < 2)
                    //    {
                    //        data.doors.Remove(d);
                    //        data.graph.RemoveNode(d);
                    //    }
                    //}
                }

                //Remove one so the number to remove have to remove one
                removeCounted++;
            }
            else
            {
                //Dungeon doesn't fully access, return
                data.graph.AddNode(roomToRemove);
                foreach (var d in connectedDoor)
                {
                    data.graph.AddEdge(roomToRemove, d);
                }

            }
        }  
    }

    /// <summary>
    /// The function use to cut off the door and keep the dungeon's door is fewest but the dungeon still completely access.
    /// </summary>
    /// <param name="data"></param>
    public static IEnumerator CutOffTheDoor(DungeonData data, Func<IEnumerator> onStep)
    {
        foreach(var d in BFSSpanningTree(data))
        {
            RemoveDoor(d, data);
            if (onStep != null) yield return onStep.Invoke();

        }
    }

    /// <summary>
    /// Function use to completely remove the room from data, graph and update the graph
    /// </summary>
    /// <param name="room"></param>
    /// <param name="data"></param>
    public static void RemoveRoom(RectInt room, DungeonData data)
    {
        //This function is complexity than door removing because when delete the door, we don't have to delete the room but the room is constrary
        if (data.rooms.Contains(room))
        {
            List<RectInt> neiDoor = new List<RectInt>(data.graph.GetNeighbors(room));//Modify to solve Spanning tree bug
            foreach(var door in neiDoor)
            {
                RemoveDoor(door, data);
            }
            data.rooms.Remove(room);
            data.graph.RemoveNode(room);
        }    
    }

    /// <summary>
    /// Function use to completely remove the door from data, graph and update the graph
    /// </summary>
    /// <param name="door">Door RectInt</param>
    /// <param name="data">Dungeon Data</param>
    public static void RemoveDoor(RectInt door, DungeonData data)
    {
        if (data.doors.Contains(door))
        {
            data.doors.Remove(door);
            data.graph.RemoveNode(door);
        }
    }

    #endregion


}