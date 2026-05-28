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

public static class ProceduralGeneratorLogic
{
    //Toàn bộ region được xấp sếp theo flow chạy của dự án
    //Xử lý logic để tạo ra các phòng trong dungeon
    #region Space Partitioning(BSP)
    public static IEnumerator BSP(List<RectInt> rooms, int minWidth, int minHeight, int wallThick, DungeonData data, float animationTime)
    {
        //Setup hàng đợi
        Queue<RectInt> roomsToCut = new Queue<RectInt>();
        foreach(var r in rooms) roomsToCut.Enqueue(r);
        data.rooms.Clear();
        //Điều kiện
        while (roomsToCut.Count > 0)
        {
            //Lấy ra
            RectInt remainer = roomsToCut.Dequeue();
            if (remainer.width >= minWidth * 2 || remainer.height >= minHeight * 2)
            {
                if (remainer.width >= remainer.height)
                {
                    if (remainer.width >= minWidth * 2)
                    {
                        //Cắt dọc
                        var (room_1, room_2) = SplitVertical(minWidth, wallThick, remainer);
                        roomsToCut.Enqueue(room_1);
                        roomsToCut.Enqueue(room_2);
                    }
                    else
                    {
                        //Cắt ngang
                        var (room_1, room_2) = SplitHorizontal(minHeight, wallThick, remainer);
                        roomsToCut.Enqueue(room_1);
                        roomsToCut.Enqueue(room_2);
                    }    
                }
                else
                {
                    if (remainer.height >= minHeight * 2)
                    {
                        //Cắt ngang
                        var (room_1, room_2) = SplitHorizontal(minHeight, wallThick, remainer);
                        roomsToCut.Enqueue(room_1);
                        roomsToCut.Enqueue(room_2);
                    }
                    else
                    {
                        //Cắt dọc
                        var (room_1, room_2) = SplitVertical(minWidth, wallThick, remainer);
                        roomsToCut.Enqueue(room_1);
                        roomsToCut.Enqueue(room_2);
                    }    
                }    
            }
            else
            {
                data.rooms.Add(remainer);
                yield return new WaitForSeconds(animationTime);
            }
        }
    }
    #endregion

    #region Graph
    /// <summary>
    /// Create a whole graph to use
    /// </summary>
    /// <param name="data"></param>
    public static IEnumerator GraphCreate(DungeonData data, float animationTime)
    {
        data.graph.RemoveGraph();
        for(int i = 0; i < data.rooms.Count; i++)
        {
            data.graph.AddNode(data.rooms[i]);
            yield return new WaitForSeconds(animationTime);
        }
    }

    /// <summary>
    /// Thêm single node và hàng xóm xung quanh
    /// </summary>
    /// <param name="input"></param>
    /// <param name="data"></param>
    public static void GraphAdd(RectInt input, DungeonData data)
    {
        data.graph.AddNode(input);
        foreach (var room in data.rooms)
        {
            if(input != room && AlgorithmsUtils.Intersects(input, room))
            {
                data.graph.AddEdge(input, room);
            }    
        }    

    }
    #endregion

    #region BFS Function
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

    #region Grid
    /// <summary>
    /// This function use to carve a grid from dungeon data, with value 1 is wall and 0 is nothing
    /// </summary>
    /// <param name="data"></param>
    /// <param name="dungeonBound"></param>
    public static void GridCreate(DungeonData data, RectInt dungeonBound)
    {
        //setup the grid by the dungeon size
        data.grid = new int[dungeonBound.width + 1, dungeonBound.height + 1];

        //Fill all the grid with 1
        for(int x = 0; x < data.grid.GetLength(0); x++)
            for(int y = 0; y < data.grid.GetLength(1); y++)
            {
                data.grid[x, y] = 1;
            }

        //Carve the floor on the grid with 0
        foreach (var r in data.rooms)
        {
            for (int x = r.xMin; x <= r.xMax; x++)
                for (int y = r.yMin; y <= r.yMax; y++)
                {
                    //Coordinate Normalization 
                    data.grid[x - dungeonBound.xMin, y - dungeonBound.yMin] = 0;
                }
        }

        foreach (var w in data.walls)
        {
            for (int x = w.xMin; x <= w.xMax; x++)
                for (int y = w.yMin; y <= w.yMax; y++)
                {
                    //Coordinate Normalization 
                    data.grid[x - dungeonBound.xMin, y - dungeonBound.yMin] = 1;
                }
        }

        // 4. BỨC TƯỜNG BIÊN GIỚI (CỐ ĐỊNH)
        // Dùng vòng lặp ép buộc viền ngoài cùng của Grid phải luôn là 1
        for (int x = 0; x < data.grid.GetLength(0); x++)
        {
            data.grid[x, 0] = 1; // Cạnh dưới
            data.grid[x, data.grid.GetLength(1) - 1] = 1; // Cạnh trên
        }
        for (int y = 0; y < data.grid.GetLength(1); y++)
        {
            data.grid[0, y] = 1; // Cạnh trái
            data.grid[data.grid.GetLength(0) - 1, y] = 1; // Cạnh phải
        }

        //Carve the door on thẻ grid into 0, the cells of door become to floor
        foreach (var d in data.doors)
        {
            for (int x = d.xMin; x <= d.xMax; x++)
                for (int y = d.yMin; y <= d.yMax; y++)
                {
                    data.grid[x - dungeonBound.xMin, y - dungeonBound.yMin] = 0;
                }
        }
    }
    #endregion

    #region Path Finding
    #endregion



    //Các function được sử dụng 
    #region External Function
    /// <summary>
    /// Cắt dọc, Split Vertical, theo logic BSP nên luôn nhận vào 1 giá trị lvà trả ra 2 giá trị, dùng tuple để trả giá trị
    /// </summary>
    /// <param name="minWidth"> </param>
    /// <param name="wallThick"></param>
    /// <param name="input"></param>
    /// <returns></returns>
    public static (RectInt, RectInt) SplitVertical(int minWidth, int wallThick, RectInt input)//Dùng tuple để trả về 2 giá trị cùng lúc
    {
        int xSplit = Random.Range(minWidth, input.width - minWidth);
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
        int ySplit = Random.Range(Height, remainer.height - Height);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, remainer.width, ySplit);
        RectInt remain = new RectInt(remainer.xMin, room.yMax - wallThick, remainer.width, remainer.yMax - (room.yMax - wallThick));
        return (room, remain);
    }

    /// <summary>
    /// Use to spliting doors, wall and use these data to update the graph.
    /// </summary>
    /// <param name="data"></param>
    public static IEnumerator DoornWallSpliting(DungeonData data,float animationTime)
    {
        data.doors.Clear();
        for (int i = 0; i < data.rooms.Count; i++)
        {
            for (int j = i + 1; j< data.rooms.Count; j++)
            {
                RectInt r = data.rooms[i];
                RectInt nei = data.rooms[j];
                if (AlgorithmsUtils.Intersects(r, nei) && r != nei)
                {
                    RectInt overLap = AlgorithmsUtils.Intersect(r, nei);
                    RectInt wall = new RectInt(overLap.xMin, overLap.yMin, overLap.width, overLap.height);
                    data.walls.Add(overLap);
                    if (overLap.size.x > 3 || overLap.size.y > 3)
                    {
                        //Add door to the data
                        RectInt door = new RectInt(overLap.xMin + (overLap.width / 2), overLap.yMin + (overLap.height / 2), 1, 1);
                        data.doors.Add(door);

                        //Add door to the graph
                        data.graph.AddNode(door);

                        //Connect the edge from 2 room tight to this door
                        data.graph.AddEdge(r, door);
                        data.graph.AddEdge(nei, door);
                        yield return new WaitForSeconds(animationTime);

                    }
                }

            }    
        }    
    }

    /// <summary>
    /// Use to cut off the smallest room and check by BFS method to ensure that the dungeon is fully access 
    /// </summary>
    public static IEnumerator CutOffTheRoom(DungeonData data, float percen, float animaionTime)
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
                yield return new WaitForSeconds(animaionTime);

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
    public static IEnumerator CutOffTheDoor(DungeonData data, float animationTime)
    {
        foreach(var d in BFSSpanningTree(data))
        {
            RemoveDoor(d, data);
            yield return new WaitForSeconds(animationTime);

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






    #region old System
    public static void RemoveSmallRoom(DungeonData data, int wallThick)
    {
        if (data.rooms.Count < 5) return;
        data.rooms.Sort((a, b) => (a.width * a.height).CompareTo(b.width * b.height));
        int numToRemove = Mathf.CeilToInt(data.rooms.Count * 0.2f);
        data.rooms.RemoveRange(0, numToRemove);

        ValidWallCheck(data);
    }
    public static void WallSplit(List<RectInt> rooms, HashSet<RectInt> walls, HashSet<RectInt> doors)
    {
        for (int i = 0; i < rooms.Count; i++)
        {
            for (int j = i + 1; j < rooms.Count; j++)
            {
                RectInt roomA = rooms[i];
                RectInt roomB = rooms[j];
                if (AlgorithmsUtils.Intersects(roomA, roomB))
                {
                    RectInt overlapSpace = AlgorithmsUtils.Intersect(roomA, roomB);
                    if (overlapSpace.width > 1 || overlapSpace.height > 1)
                    {
                        for (int x = overlapSpace.xMin; x < overlapSpace.xMax; x++)
                            for (int y = overlapSpace.yMin; y < overlapSpace.yMax; y++)
                            {
                                RectInt wall = new RectInt(x, y, 1, 1);
                                walls.Add(wall);
                            }
                    }
                }
            }
        }
    }
    public static void DungeonWall(HashSet<RectInt> walls, RectInt DungeonBound)
    {
        for (int x = DungeonBound.xMin; x < DungeonBound.xMax; x++)
        {
            walls.Add(new RectInt(x, DungeonBound.yMin, 1, 1)); // Cạnh dưới
            walls.Add(new RectInt(x, DungeonBound.yMax - 1, 1, 1)); // Cạnh trên
        }
        for (int y = DungeonBound.yMin; y < DungeonBound.yMax; y++)
        {
            walls.Add(new RectInt(DungeonBound.xMin, y, 1, 1)); // Cạnh trái
            walls.Add(new RectInt(DungeonBound.xMax - 1, y, 1, 1)); // Cạnh phải
        }
    }
    public static void DoorSplit(DungeonData data)
    {
        Queue<int> queue = new Queue<int>();
        bool[] visited = new bool[data.rooms.Count];

        queue.Enqueue(0);
        visited[0] = true;

        while (queue.Count > 0)
        {
            int i = queue.Dequeue();
            for (int j = 0; j < data.rooms.Count; j++)
            {
                if (i == j) continue;
                if (AlgorithmsUtils.Intersects(data.rooms[i], data.rooms[j]) && !visited[j])
                {
                    RectInt overLapSpace = AlgorithmsUtils.Intersect(data.rooms[j], data.rooms[i]);
                    if (overLapSpace.width > 2 || overLapSpace.height > 2)
                    {
                        RectInt door = new RectInt((int)overLapSpace.center.x, (int)overLapSpace.center.y, 1, 1);
                        data.doors.Add(door);
                        data.walls.Remove(door);

                        queue.Enqueue(j);
                        visited[j] = true;
                    }
                    else
                    {
                        visited[j] = false;
                    }


                }
            }
        }


        List<RectInt> connectedRooms = new List<RectInt>();
        for (int i = 0; i < data.rooms.Count; i++)
        {
            if (visited[i])
            {
                connectedRooms.Add(data.rooms[i]);
            }
        }

        data.rooms.Clear();
        foreach (var r in connectedRooms)
        {
            data.rooms.Add(r);
        }

        ValidWallCheck(data);

    }
    public static void ValidWallCheck(DungeonData data)
    {

        HashSet<RectInt> validWalls = new HashSet<RectInt>();
        foreach (var w in data.walls)
        {
            foreach (var r in data.rooms)
            {
                if (AlgorithmsUtils.IsWallAjacentRoom(w, r))
                {
                    validWalls.Add(w);
                    break;
                }
            }
        }

        data.walls.Clear();
        foreach (var wall in validWalls)
        {
            data.walls.Add(wall);
        }
    }
    #endregion

}