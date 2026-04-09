using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using Unity.Jobs;
using UnityEngine.UIElements;
using Unity.VisualScripting;
using System.ComponentModel.Design;
using UnityEditor;

public static class ProceduralGeneratorLogic
{
    public struct DungeonData
    {
        public List<RectInt> zones;
        public List<RectInt> rooms;
        public HashSet<RectInt> walls;
        public HashSet<RectInt> doors;
    }

    public static DungeonData GeneratorLogic(RectInt DungeonBound, int minWidth, int minHeight, int wallThick)
    {
        DungeonData data = new DungeonData();
        data.zones = new List<RectInt>();
        data.rooms = new List<RectInt>();
        data.walls = new HashSet<RectInt>();
        data.doors = new HashSet<RectInt>();

        List<RectInt> zones = data.zones;
        List<RectInt> rooms = data.rooms;
        HashSet<RectInt> walls = data.walls;
        HashSet<RectInt> doors = data.doors;

        RectInt remainer = DungeonBound;

        // Vẽ khung bao ngoài ban đầu
        DebugDrawingBatcher.DrawBatcher(remainer, Color.yellow);
        DungeonWall(walls, DungeonBound);
        // Chỗ này Long có thể giữ nguyên logic Split ban đầu của bạn 
        // hoặc đưa thêm zones.Add(remainer) vào cuối vòng lặp
        zones.Add(remainer);

        // Bước 2: Chia Zone thành các phòng nhỏ (Rooms)
        List<RectInt> zoneToSplit = new List<RectInt>(zones);
        rooms.Clear();
        while (zoneToSplit.Count > 0)
        {
            RectInt remain = zoneToSplit[0];
            zoneToSplit.RemoveAt(0);
            if (remain.width >= minWidth * 2 || remain.height >= minHeight * 2)
            {
                if (remain.width >= remain.height)
                {
                    remain = SplitVertical(minWidth, wallThick, zoneToSplit, remain);
                    zoneToSplit.Add(remain);
                }
                else
                {
                    remain = SplitHorizontal(minHeight, wallThick, zoneToSplit, remain);
                    zoneToSplit.Add(remain);
                }
            }
            else
            {
                rooms.Add(remain);
            }
        }

        // Bước 3: Hậu xử lý
        WallSplit(rooms, walls, doors);
        RemoveSmallRoom(data, wallThick);
        DoorSplit(data);


        foreach (var room in rooms)
        {
            DebugDrawingBatcher.DrawBatcher(room, Color.yellow);

        }
        foreach (var wall in walls)
        {
            DebugDrawingBatcher.DrawBatcher(wall, Color.blue);
        }

        foreach(var door in doors)
        {
            DebugDrawingBatcher.DrawBatcher(door, Color.black);
        }
        return data;
    }

    public static RectInt SplitVertical(int Width, int wallThick, List<RectInt> list, RectInt remainer)
    {
        int xSplit = Random.Range(Width, remainer.width - Width);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, xSplit, remainer.height);
        RectInt remain = new RectInt(room.xMax - 1, remainer.yMin, remainer.xMax - (room.xMax - 1), remainer.height);

        list.Add(room);
        return remain;
    }

    public static RectInt SplitHorizontal(int Height, int wallThick, List<RectInt> list, RectInt remainer)
    {
        int ySplit = Random.Range(Height, remainer.height - Height);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, remainer.width, ySplit);
        RectInt remain = new RectInt(remainer.xMin, room.yMax - 1, remainer.width, remainer.yMax - (room.yMax - 1));

        list.Add(room);
        return remain;
    }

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