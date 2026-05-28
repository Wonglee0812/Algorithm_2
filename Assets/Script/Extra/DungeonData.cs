using System.Collections.Generic;
using UnityEditor.Embree;
using UnityEngine;

public class DungeonData
{
    public List<RectInt> rooms;
    public List<RectInt> walls;
    public List<RectInt> doors;
    public int[,] grid;
    public List<GameObject> visualData;
    public Graph<RectInt> graph;
}