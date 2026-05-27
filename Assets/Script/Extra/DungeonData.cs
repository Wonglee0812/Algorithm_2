using System.Collections.Generic;
using UnityEditor.Embree;
using UnityEngine;

public struct DungeonData
{
    public List<RectInt> rooms;
    public HashSet<RectInt> walls;
    public HashSet<RectInt> doors;
    public int[,] grid;
    public Graph<RectInt> graph;
}