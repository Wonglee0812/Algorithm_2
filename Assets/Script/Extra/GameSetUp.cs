using UnityEngine;
using System;
using Unity.AI.Navigation;
public class GameSetUp : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DungeonGeneratorControl dungeonControl;
    [SerializeField] private NavMeshSurface navMeshSurface;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private GameObject playerPrefab;
    void Start()
    {
        if(cameraController != null)
            cameraController.enabled = false;

        if(dungeonControl != null)
            dungeonControl.OnDungeonGenerated += InitializeGame;

    }
    /// <summary>
    /// Initialize game, bake navMesh, spawn player object and turn on camera control
    /// </summary>
    private void InitializeGame()
    {
        //Get data
        DungeonData data = dungeonControl.GetData();
        //Bake nav surface
        if(navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }    
        //Caculate spawning position
        Vector2 spawnNode = PathFinding.GetClosestPosition(Vector3.zero, data.pathNodes);
        Vector3 spawnPosition = new Vector3(spawnNode.x, 1f, spawnNode.y);
        if(playerPrefab != null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if(player != null)
            {
                GameObject.Destroy(player);
            }
            player = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            cameraController.player = player;

        }

        if (cameraController != null)
        {
            cameraController.enabled = true;
            cameraController.Dungeoncontroller = dungeonControl;
        }

    }
    /// <summary>
    /// Unsubscribe from the event when an object is deleted.
    /// </summary>
    private void OnDestroy()
    {
        if (dungeonControl != null)
        {
            dungeonControl.OnDungeonGenerated -= InitializeGame;
        }
    }
}
