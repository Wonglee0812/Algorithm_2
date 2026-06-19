using NaughtyAttributes;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;

public enum ExecutionMode { Instant, TimeBased, StepByStep }
public enum PathFindingMode { BFS, AStar}

[Serializable]
public class DungeonSettings
{
    public RectInt DungeonBound;
    public PathFindingMode currentPathFinding = PathFindingMode.BFS;
    public int roomsMinWidth, roomsMinHeight, wallThick;
    [Range(0f, 1f)] public float percentageRoomToCutoff = 0.3f;
}

[Serializable]
public class GizmoSettings
{
    [Header("Execution Mode")]
    public ExecutionMode currentMode = ExecutionMode.TimeBased;
    public float animationTime = 0.1f;
    public KeyCode stepKey = KeyCode.Space;

    [Header("Gizmo Toggles")]
    public bool showZones = true;
    public bool showRooms = true;
    public bool showWalls = true;
    public bool showDoors = true;
    public bool showGraph = true;
    public bool showPathNodes = true;
    public bool showGridNumbers = false;
}

[Serializable]
public class VisualSettings
{
    public bool enableMarchingSquare = false;
    public bool enableFloodFill = false;
    public List<GameObject> dungeonPrefabs;
}
public class DungeonGeneratorControl : MonoBehaviour
{
    // Manages the overall procedural dungeon generation pipeline.
    [Header("Settings")]
    [SerializeField] private DungeonSettings dungeonSettings = new DungeonSettings();
    [Space]
    [SerializeField] private VisualSettings visualSettings = new VisualSettings();
    [Space]
    [SerializeField] private GizmoSettings gizmoSettings = new GizmoSettings();
    [Space]
    [Header("Reference")]
    private DungeonData data = new DungeonData();
    [HideInInspector]
    public Action OnDungeonGenerated;
    public DungeonData GetData() => data;
    public PathFindingMode GetMode() => dungeonSettings.currentPathFinding;

    [Button("Generate Dungeon")]
    public void DungeonGenerator()
    {
        //Clear
        DebugDrawingBatcher.Instance.ClearBatcher();
        //Setup
        data.rooms = new List<RectInt>();
        data.pendingZones = new List<RectInt>();
        data.doors = new List<RectInt>();
        data.walls = new HashSet<RectInt>();
        data.graph = new Graph<RectInt>();
        data.visualData = new List<GameObject>(visualSettings.dungeonPrefabs);
        //Dungeon parameter
        //DrawOutline
        data.rooms.Add(dungeonSettings.DungeonBound);
        //Generator
        StartCoroutine(LogicControl());
        //Debug
        DebugController();
    }


    #region 1. Controller
    public IEnumerator LogicControl()
    {
        //Split the room
        yield return StartCoroutine(ProceduralGeneratorLogic.BSP(data.rooms, dungeonSettings.roomsMinWidth, dungeonSettings.roomsMinHeight, dungeonSettings.wallThick, data, OnStepCompleted));

        //Setup and crete the graph by the rooms data
        yield return StartCoroutine(ProceduralGeneratorLogic.GraphCreate(data, OnStepCompleted));

        //Spliting the door and use these door to continue update the graph
        yield return StartCoroutine(ProceduralGeneratorLogic.DoornWallSpliting(data, OnStepCompleted));

        //Cut off % smallest room
        yield return StartCoroutine(ProceduralGeneratorLogic.CutOffTheRoom(data, dungeonSettings.percentageRoomToCutoff, OnStepCompleted));

        //Cut off the door, spanning tree
        yield return StartCoroutine(ProceduralGeneratorLogic.CutOffTheDoor(data, OnStepCompleted));

        //Create a grid 2D for visual draw
        yield return StartCoroutine(ProceduralGeneratorLogic.GridCreate(data, dungeonSettings.DungeonBound, OnStepCompleted));

        //Fill wall by marching square if enable
        if (visualSettings.enableMarchingSquare)
            yield return StartCoroutine(VisualDrawing.MarchingSquare(data, dungeonSettings.DungeonBound, OnStepCompleted));

        //Flood fill
        if (visualSettings.enableFloodFill)
        {
            //Take first room center position
            int centerX = data.rooms[0].xMin + (data.rooms[0].width / 2);
            int centerY = data.rooms[0].yMin + (data.rooms[0].height / 2);

            //Transfer position to local index
            Vector2Int localStartNode = new Vector2Int(centerX - dungeonSettings.DungeonBound.xMin, centerY - dungeonSettings.DungeonBound.yMin);
            yield return StartCoroutine(VisualDrawing.FloodFill(data, localStartNode, 0, 2, dungeonSettings.DungeonBound, OnStepCompleted));
        }

        //Generate pathfinding node
        yield return StartCoroutine(ProceduralGeneratorLogic.GeneratePathNode(data, dungeonSettings.DungeonBound, OnStepCompleted));

        //DebugDrawingBatcher.Instance.ClearBatcher();

        OnDungeonGenerated?.Invoke();
    }

    public void DebugController()
    {
        //Clear old batcher
        DebugDrawingBatcher.Instance.ClearBatcher();
        //Draw zone
        if(data.pendingZones != null && gizmoSettings.showZones)
        {
            foreach (var z in data.pendingZones)
            {
                Vector3 center = new Vector3(z.xMin + z.width / 2f, 0f, z.yMin + z.height / 2f);
                Vector3 size = new Vector3(z.width, 0f, z.height);
                DebugDrawingBatcher.Instance.DrawCube(center, size, Color.yellow);
            }
        }

        //Draw room
        if (data.rooms != null && gizmoSettings.showRooms)
        {
            foreach (var r in data.rooms)
            {
                Vector3 center = new Vector3(r.xMin + r.width / 2f, 0f, r.yMin + r.height / 2f);
                Vector3 size = new Vector3(r.width, 0f, r.height);
                Vector3 centerHeight = new Vector3(r.xMin + r.width / 2f, 1.1f, r.yMin + r.height / 2f);
                Vector3 sizeHeight = new Vector3(r.width, 2f, r.height);
                DebugDrawingBatcher.Instance.DrawCube(center, size, Color.yellow);
                DebugDrawingBatcher.Instance.DrawCube(centerHeight, sizeHeight, Color.blue);
            }

        }

        //Draw door
        if (data.doors != null && gizmoSettings.showDoors)
        {
            foreach (var d in data.doors)
            {
                Vector3 center = new Vector3(d.xMin + d.width / 2f, 0.5f, d.yMin + d.height / 2f);
                Vector3 size = new Vector3(d.width, 1f, d.height);
                DebugDrawingBatcher.Instance.DrawCube(center, size, Color.cyan);
            }

        }

        //Draw Graph
        if (data.graph != null && data.graph.GetEdges() != null && gizmoSettings.showGraph)
        {
            foreach (var edge in data.graph.GetEdges())
            {

                Vector3 p1 = new Vector3(edge.Item1.center.x, 1.5f, edge.Item1.center.y);
                Vector3 p2 = new Vector3(edge.Item2.center.x, 1.5f, edge.Item2.center.y);

                DebugDrawingBatcher.Instance.DrawSphere(p1, 0.5f, Color.red);
                DebugDrawingBatcher.Instance.DrawSphere(p2, 0.5f, Color.red);

                DebugDrawingBatcher.Instance.DrawLine(p1, p2, Color.red);
            }
        }

        //Draw pathNode
        if (data.pathNodes != null && gizmoSettings.showPathNodes)
        {
            foreach (var node in data.pathNodes)
            {
                // Elevate the Y-axis to 0.5f to ensure the visual node sits above the floor mesh.
                Vector3 pos = new Vector3(node.x, 0.5f, node.y);
                DebugDrawingBatcher.Instance.DrawSphere(pos, 0.2f, Color.cyan);
            }
        }

        //Draw grid
        if(data.grid != null && gizmoSettings.showGridNumbers)
        {
            for (int x = 0; x < data.grid.GetLength(0); x++)
            {
                for(int y = 0; y < data.grid.GetLength(1); y++)
                {
                    int value = data.grid[x, y];
                    Vector3 pos = new Vector3(x + dungeonSettings.DungeonBound.xMin + 0.5f, 0f, y + dungeonSettings.DungeonBound.yMin + 0.5f);

                    Color textColor = Color.black;
                    if(value == 0) textColor = Color.white;
                    else if (value != 1) textColor = Color.white;

                    DebugDrawingBatcher.Instance.DrawText(pos, value.ToString(), textColor);
                }    
            }    
        }    
    }
    #endregion

    #region 2. Execution
    public IEnumerator ExecutionCheck()
    {
        switch(gizmoSettings.currentMode)
        {
            case ExecutionMode.Instant:
                yield break;
            case ExecutionMode.TimeBased:
                yield return new WaitForSeconds(gizmoSettings.animationTime);
                break;
            case ExecutionMode.StepByStep:
                yield return new WaitUntil(() => Input.GetKeyDown(gizmoSettings.stepKey));
                //Wait for Space key release to avoid drifting
                yield return new WaitUntil(() => Input.GetKeyUp(gizmoSettings.stepKey));
                break;
        }    
    }
    public IEnumerator OnStepCompleted()
    {
        DebugController();               
        yield return ExecutionCheck();
    }

    #endregion
}
