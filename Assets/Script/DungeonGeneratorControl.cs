using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGeneratorControl : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private RectInt DungeonBound;
    [SerializeField] private int minWidth, minHeight, wallThick;
    [SerializeField] private bool showDebug;
    [Header("Reference")]
    [SerializeField] private GameObject wallPrefabs;
    [SerializeField] private GameObject floorPrefabs;
    private HashSet<Vector3> walls = new HashSet<Vector3>();
    private List<RectInt> rooms = new List<RectInt>();
    private ProceduralGeneratorLogic.DungeonData data;
    [Button("Generate Dungeon")]
    public void DungeonGenerator()
    {
        rooms.Clear();
        data = ProceduralGeneratorLogic.GeneratorLogic(DungeonBound, minWidth, minHeight, wallThick);

        if (data.rooms != null)
        {
            rooms.AddRange(data.rooms);
        }
        VisualDrawing.DrawVisual(data, wallPrefabs, floorPrefabs);
    }


    private void OnDrawGizmos()
    {
        if (!showDebug && (rooms == null || rooms.Count == 0) ) return;

        Gizmos.color = Color.white; // Phải set màu trước khi vẽ
        foreach (var r in rooms)
        {
            // RectInt.center trả về Vector2 (tâm của hình chữ nhật)
            // Ta chuyển nó sang không gian 3D (X, 0, Z)
            Vector3 center = new Vector3(r.x + r.width / 2f, (5/2) + 0.5f, r.y + r.height / 2f);
            Vector3 size = new Vector3(r.width, 5f, r.height); // Cho chút độ dày 0.1 để dễ nhìn
            Gizmos.DrawWireCube(center, size);
        }
    }

}
