using System.Collections.Generic;
using UnityEngine;

public struct DungeonData
{
    public List<RectInt> rooms;
    public HashSet<RectInt> walls;
    public HashSet<RectInt> doors;
    public int[,] grid;
}