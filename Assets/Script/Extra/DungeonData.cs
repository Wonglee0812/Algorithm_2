using System.Collections.Generic;
using UnityEditor.Embree;
using UnityEngine;

public class DungeonData
{
    public List<RectInt> rooms;
    public HashSet<RectInt> walls;
    public List<RectInt> doors;
    public int[,] grid;
    public Graph<RectInt> graph;
}