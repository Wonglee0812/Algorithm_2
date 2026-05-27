using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DungeonGeneratorControl : MonoBehaviour
{
    //Quản lý quá trình tạo ra dungeon
    [Header("Settings")]
    [SerializeField] private RectInt DungeonBound;
    [SerializeField] private float animationTime;
    [Space]
    [Tooltip("Setting the room properties")]
    [SerializeField] private int roomsMinWidth, roomsMinHeight, wallThick;
    [Space]
    [Header("Reference")]
    [SerializeField] private List<GameObject> DungeonPrefabs;
    private DungeonData data = new DungeonData();
    [Button("Generate Dungeon")]
    public void DungeonGenerator()
    {
        //Setup
        data.rooms = new List<RectInt>();
        data.walls = new HashSet<RectInt>();
        data.doors = new List<RectInt>();
        data.graph = new Graph<RectInt>();
        DebugDrawingBatcher.Instance.ClearBatcher();
        //DrawOutline
        data.rooms.Add(DungeonBound);
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.yellow, data.rooms);
        //Generator
        StartCoroutine(Generator());
    }

    public IEnumerator Generator()
    {
        //Split the room
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.yellow, data.rooms);
        yield return StartCoroutine(ProceduralGeneratorLogic.BSP(data.rooms, roomsMinWidth, roomsMinHeight, wallThick, data, animationTime));

        //Setup and crete the graph by the rooms data first
        ProceduralGeneratorLogic.GraphCreate(data);

        //Spliting the door and use these door to continue update the graph
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.cyan, data.doors);
        yield return StartCoroutine(ProceduralGeneratorLogic.DoorSpliting(data, animationTime));

        //Draw the graph
        {//Take the graph data, transfer to Point/Position/Center and Line/Neighbor/Edges
            List<Vector3> point = new List<Vector3>();
            List<(Vector3, Vector3)> line = new List<(Vector3, Vector3)>();
            foreach (var p in data.graph.GetGraph())
            {
                point.Add(new Vector3(p.center.x, 0, p.center.y));
                DebugDrawingBatcher.Instance.DrawDebugGraph(Color.blue, point, line);
                yield return new WaitForSeconds(animationTime);
            }
            foreach (var l in data.graph.GetEdges())
            {
                Vector3 p1 = new Vector3(l.Item1.center.x, 0, l.Item1.center.y);
                Vector3 p2 = new Vector3(l.Item2.center.x, 0, l.Item2.center.y);
                line.Add((p1, p2));
                DebugDrawingBatcher.Instance.DrawDebugGraph(Color.blue, point, line);
                yield return new WaitForSeconds(animationTime);
            }
        }

        //Cut off % smallest room
        //StartCoroutine(ProceduralGeneratorLogic.CutOffTheRoom(data, 1f, animationTime));

    }    
}
