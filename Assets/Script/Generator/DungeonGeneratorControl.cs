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
        //DrawOutline
        data.rooms.Add(DungeonBound);
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.yellow, data.rooms);
        //Generator
        StartCoroutine(Generator());
    }

    public IEnumerator Generator()
    {
        //Split the room
        //data.rooms = ProceduralGeneratorLogic.BSP(data.rooms, roomsMinWidth, roomsMinHeight, wallThick, data).rooms;
        yield return StartCoroutine(ProceduralGeneratorLogic.BSP(data.rooms, roomsMinWidth, roomsMinHeight, wallThick, data, animationTime));
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.yellow, data.rooms);

        yield return StartCoroutine(ProceduralGeneratorLogic.DoorSpliting(data, animationTime));
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.cyan, data.doors);

        //Create the graph
        yield return StartCoroutine(ProceduralGeneratorLogic.GraphCreate(data));
        {//Lấy graph point và line để vẽ
            List<Vector3> point = new List<Vector3>();
            foreach (var p in data.graph.GetGraph())
            {
                point.Add(new Vector3(p.center.x, 0, p.center.y));
                yield return new WaitForSeconds(animationTime);
            }
            List<(Vector3, Vector3)> line = new List<(Vector3, Vector3)>();
            foreach (var l in data.graph.GetEdges())
            {
                line.Add(((new Vector3(l.Item1.center.x, 0, l.Item1.center.y), new Vector3(l.Item2.center.x, 0, l.Item2.center.y))));
                yield return new WaitForSeconds(animationTime);

            }
            DebugDrawingBatcher.Instance.DrawDebugGraph(Color.blue, point, line);

        }

    }    
}
