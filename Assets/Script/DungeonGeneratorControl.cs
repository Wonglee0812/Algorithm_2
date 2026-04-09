using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGeneratorControl : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private RectInt DungeonBound;
    [SerializeField] private int minWidth, minHeight, wallThick;

    private HashSet<Vector3> walls = new HashSet<Vector3>();
    private List<RectInt> rooms = new List<RectInt>();

    [Button("Generate Dungeon")]
    public void DungeonGenerator()
    {
        rooms = ProceduralGeneratorLogic.GeneratorLogic(DungeonBound, minWidth, minHeight, wallThick);
    }


}
