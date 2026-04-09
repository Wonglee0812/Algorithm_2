using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
public class ProceduralGeneratorLogic : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private RectInt DungeonBound;
    [SerializeField] private int minWidth, minHeight, wallThick;



    private HashSet<Vector3> walls = new HashSet<Vector3>();
    private RectInt remainer;

    [Button("Generate Dungeon")]
    public void DungeonGenerator()
    {
        GeneratorLogic();
    }    



    private void GeneratorLogic()
    {
        List<RectInt> rooms = new List<RectInt>();

        //Clear all list
        rooms.Clear();
        remainer = DungeonBound;


        //Check and split the big room into zone
        while (remainer.height >= minHeight || remainer.width >= minWidth)
        {
            if (remainer.height > minHeight * 2)
            {
                remainer = SplitHorizontal(minHeight, wallThick,rooms);
                if (remainer.width > minWidth * 2)
                {
                    remainer = SplitVertical(minHeight, wallThick,rooms);
                }
            }
        }    



    }    

    private RectInt SplitVertical(int Width, int wallThick,List<RectInt> rooms)
    {
        int xSplit = Random.Range(Width, remainer.width - Width);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, xSplit, remainer.height);
        RectInt remain = new RectInt(room.xMax - 1, remainer.yMin, remainer.xMax - (room.xMax - 1), remainer.height);
        rooms.Add(room);
        return remain;
    }   
    private RectInt SplitHorizontal(int Height, int wallThick, List<RectInt> rooms)
    {
        int ySplit = Random.Range(Height, remainer.height - Height);
        RectInt room = new RectInt(remainer.xMin, remainer.yMin, remainer.width, ySplit);
        RectInt remain = new RectInt(remainer.xMin, room.yMax, remainer.width, remainer.yMax - (room.yMax -1));
        rooms.Add(room);
        return remain;
    }    
}
