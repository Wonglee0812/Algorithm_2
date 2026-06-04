using System.Collections.Generic;
using UnityEditor.Embree;
using UnityEngine;

public class DungeonData
{
    public List<RectInt> rooms;
    public List<RectInt> pendingZones;
    public HashSet<RectInt> walls;
    public List<RectInt> doors;
    public int[,] grid;
    public List<GameObject> visualData;
    public Graph<RectInt> graph;
    public HashSet<Vector2> pathNodes;
}