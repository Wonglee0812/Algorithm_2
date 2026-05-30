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
    [SerializeField] private bool isGrid, isMarching, isFloodfill;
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
        data.walls = new List<RectInt>();
        data.doors = new List<RectInt>();
        data.graph = new Graph<RectInt>();
        data.visualData = new List<GameObject>(DungeonPrefabs);
        DebugDrawingBatcher.Instance.ClearBatcher();
        //DrawOutline
        data.rooms.Add(DungeonBound);
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.yellow, data.rooms);
        DebugDrawingBatcher.Instance.DrawDebugRect(Color.cyan, data.doors);
        DebugDrawingBatcher.Instance.DrawDebugGraph(Color.blue, data.graph);
        //DebugDrawingBatcher.Instance.DrawDebugRect(Color.blue, data.walls);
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
        yield return StartCoroutine(ProceduralGeneratorLogic.DoornWallSpliting(data ,animationTime));

        //Cut off % smallest room
        yield return StartCoroutine(ProceduralGeneratorLogic.CutOffTheRoom(data, percentageRoomToCutoff, animationTime));

        //Cut off the door, spanning tree
        yield return StartCoroutine(ProceduralGeneratorLogic.CutOffTheDoor(data, animationTime));

        //Create a grid for visual draw
        ProceduralGeneratorLogic.GridCreate(data, DungeonBound);
        if(isGrid)
        DebugDrawingBatcher.Instance.DrawGrid(data.grid, DungeonBound);

        //Fill wall by marching square
        if (isMarching)
        yield return StartCoroutine(VisualDrawing.MarchingSquare(data, DungeonBound, animationTime));

        //Flood fill
        if (isFloodfill)
        {
            int centerX = data.rooms[0].xMin + (data.rooms[0].width / 2);
            int centerY = data.rooms[0].yMin + (data.rooms[0].height / 2);

            //Transfer position to local index
            Vector2Int localStartNode = new Vector2Int(centerX - DungeonBound.xMin, centerY - DungeonBound.yMin);
            yield return StartCoroutine(VisualDrawing.FloodFill(data, localStartNode,0, 2 , DungeonBound));
        }

        //NodeDraw
        yield return StartCoroutine(PathFinding.nodeDraw(data, DungeonBound, animationTime));
    }
}
