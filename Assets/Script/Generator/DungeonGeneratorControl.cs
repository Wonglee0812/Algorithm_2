using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGeneratorControl : MonoBehaviour
{
    //Quản lý quá trình tạo ra dungeon
    [Header("Settings")]
    [SerializeField] private RectInt DungeonBound;
    [Tooltip("Setting the room properties")]
    [SerializeField] private int roomsMinWidth, roomsMinHeight, wallThick;
    [Header("Reference")]
    [SerializeField] private List<GameObject> DungeonPrefabs;

    private DungeonData data = new DungeonData();
    [Button("Generate Dungeon")]
    public void DungeonGenerator()
    {
        //Setup
        data.rooms = new List<RectInt>();
        data.walls = new HashSet<RectInt>();
        data.doors = new HashSet<RectInt>();
        //DrawOutline
        data.rooms.Add(DungeonBound);
        DebugDrawingBatcher.Instance.DrawDebug(Color.blue, data.rooms);
        //Generator
        StartCoroutine(Generator());
    }

    public IEnumerator Generator()
    {
        data.rooms = ProceduralGeneratorLogic.BSP(data.rooms, roomsMinWidth, roomsMinHeight, wallThick, data).rooms;
        DebugDrawingBatcher.Instance.DrawDebug(Color.yellow, data.rooms);
        yield return null;
    }    
}
