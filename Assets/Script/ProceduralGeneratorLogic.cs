using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using Unity.Jobs;
using UnityEngine.UIElements;
using Unity.VisualScripting;

public static class ProceduralGeneratorLogic
{
    public struct DungeonData
    {
        public List<RectInt> zones;
        public List<RectInt> rooms;
        public HashSet<RectInt> walls;
        public HashSet<RectInt> doors;
    }

    public static List<RectInt> GeneratorLogic(RectInt DungeonBound, int minWidth, int minHeight, int wallThick)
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

        // Bước 1: Chia khối lớn thành các Zone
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
        RemoveSmallRoom(data);
        WallSplit(rooms, walls, doors);

        return rooms;
    }

    public static RectInt SplitVertical(int Width, int wallThick, List<RectInt> list, RectInt remainer)
    {
        int xSplit = Random.Range(Width, remainer.width - Width);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, xSplit, remainer.height);
        RectInt remain = new RectInt(room.xMax - 1, remainer.yMin, remainer.xMax - (room.xMax - 1), remainer.height);

        list.Add(room);
        DebugDrawingBatcher.DrawBatcher(room, Color.yellow);
        DebugDrawingBatcher.DrawBatcher(remain, Color.yellow);
        return remain;
    }

    public static RectInt SplitHorizontal(int Height, int wallThick, List<RectInt> list, RectInt remainer)
    {
        int ySplit = Random.Range(Height, remainer.height - Height);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, remainer.width, ySplit);
        RectInt remain = new RectInt(remainer.xMin, room.yMax - 1, remainer.width, remainer.yMax - (room.yMax - 1));

        list.Add(room);
        DebugDrawingBatcher.DrawBatcher(room, Color.yellow);
        DebugDrawingBatcher.DrawBatcher(remain, Color.yellow);
        return remain;
    }

    public static void RemoveSmallRoom(DungeonData data)
    {
        if (data.rooms.Count < 5) return; // Đừng xóa nếu quá ít phòng
        data.rooms.Sort((a, b) => (a.width * a.height).CompareTo(b.width * b.height));
        int numToRemove = Mathf.CeilToInt(data.rooms.Count * 0.1f);
        data.rooms.RemoveRange(0, numToRemove);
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
                        RectInt door = new RectInt(overlapSpace.xMin + overlapSpace.width / 2, overlapSpace.yMin + overlapSpace.height / 2, 1, 1);
                        doors.Add(door);
                        DebugDrawingBatcher.DrawBatcher(door, Color.blue);

                        for (int x = overlapSpace.xMin; x < overlapSpace.xMax; x++)
                            for (int y = overlapSpace.yMin; y < overlapSpace.yMax; y++)
                            {
                                RectInt wall = new RectInt(x, y, 1, 1);
                                if (!doors.Contains(wall)) walls.Add(wall);
                            }
                    }
                    else // Trường hợp góc 1x1
                    {
                        for (int x = overlapSpace.xMin; x < overlapSpace.xMax; x++)
                            for (int y = overlapSpace.yMin; y < overlapSpace.yMax; y++)
                            {
                                walls.Add(new RectInt(x, y, 1, 1));
                            }
                    }
                }
            }
        }
    }
}