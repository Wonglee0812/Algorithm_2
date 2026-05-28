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
    [SerializeField] private float percentageRoomToCutoff;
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
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.cyan, data.doors);
        DebugDrawingBatcher.Instance.DrawDebugGraph(Color.blue, data.graph);
        //Generator
        StartCoroutine(Generator());
    }

    public IEnumerator Generator()
    {
        //Split the room
        yield return StartCoroutine(ProceduralGeneratorLogic.BSP(data.rooms, roomsMinWidth, roomsMinHeight, wallThick, data, animationTime));

        //Setup and crete the graph by the rooms data first
        yield return StartCoroutine(ProceduralGeneratorLogic.GraphCreate(data, animationTime));

        //Spliting the door and use these door to continue update the graph
        yield return StartCoroutine(ProceduralGeneratorLogic.DoorSpliting(data, animationTime));

        //Cut off % smallest room
        yield return StartCoroutine(ProceduralGeneratorLogic.CutOffTheRoom(data, percentageRoomToCutoff, animationTime));

        //Cut off the door, spanning tree
        yield return StartCoroutine(ProceduralGeneratorLogic.CutOffTheDoor(data, animationTime));

        //Create a grid for visual draw
        ProceduralGeneratorLogic.GridCreate(data, DungeonBound);
    }    
}
