using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using NaughtyAttributes;
using Unity.Jobs;
using UnityEngine.UIElements;
using System.ComponentModel.Design;
using UnityEditor;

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
    public static IEnumerator GraphCreate(DungeonData data)
    {
        data.graph.RemoveGraph();
        for(int i = 0; i < data.rooms.Count; i++)
        {
            data.graph.AddNode(data.rooms[i]);
        }

        for (int i = 0; i < data.rooms.Count; i++)
        {
            for (int j = i + 1; j < data.rooms.Count; j++)
            {
                if (AlgorithmsUtils.Intersects(data.rooms[i],data.rooms[j]))
                {
                    data.graph.AddEdge(data.rooms[i], data.rooms[j]);
                    yield return null;

                }
            }    
        }        
    }
    #endregion

    //Dò và kiểm tra đường đi bằng BFS
    #region BFS Function
    public static IEnumerator BFSPathFinding(DungeonData data)
    {
        Queue<int> q = new Queue<int>();
        bool[] visited = new bool[data.graph.GetGraph().Count];
        
        q.Enqueue(0);
        visited[0] = true;

        while (q.Count > 0)
        {
            int i = q.Dequeue();
            for(int j = 0; j < data.graph.GetGraph().Count; j++)
            {
            }
        }    
        
        yield return null;

    }
    #endregion


    #region Grid
    #endregion

    #region Path Finding
    #endregion



    //Các function được sử dụng 
    #region Function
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
    /// Dùng để tạo cửa
    /// </summary>
    /// <param name="data"></param>
    public static IEnumerator DoorSpliting(DungeonData data, float animationTime)
    {
        data.doors.Clear();
        foreach(var r in data.rooms)
        {
            foreach(var nei in data.rooms)
            {
                if (AlgorithmsUtils.Intersects(r, nei) && r != nei)
                {
                    RectInt overLap = AlgorithmsUtils.Intersect(r, nei);
                    if (overLap.size.x > 3 || overLap.size.y > 3)
                    {
                        RectInt door = new RectInt(overLap.xMin + (overLap.width / 2), overLap.yMin + (overLap.height / 2), 1, 1);
                        data.doors.Add(door);
                    }

                }
            }
            yield return new WaitForSeconds(animationTime);

        }
    }

    /// <summary>
    /// Dùng để xóa bỏ số phòng theo yêu cầu
    /// </summary>
    public static void CutOffTheRoom(DungeonData data)
    {
        if (data.rooms.Count < 5) return;
        data.rooms.Sort((a, b) => (a.width * a.height).CompareTo(b.width * b.height));
        int numToRemove = Mathf.CeilToInt(data.rooms.Count * 0.2f);
        data.rooms.RemoveRange(0, numToRemove);
    }
    #endregion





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
            if(visited[i])
            {
                connectedRooms.Add(data.rooms[i]);
            }    
        }

        data.rooms.Clear();
        foreach(var r in connectedRooms)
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
}