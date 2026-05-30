using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform player;
    void Start()
    {
        
    }
    void Update()
    {
        onCLick();
    }

    public void onCLick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                // 1. Tìm vị trí node chuột và gán vào ĐÍCH ĐẾN
                // 1. Find mouse node position and assign to DESTINATION
                PathFinding.target = PathFinding.GetClosestPosition(hit.point);

                // 2. Tìm vị trí node Player và lưu thành XUẤT PHÁT
                // 2. Find Player node position and save as START
                Vector2 startNode = PathFinding.GetClosestPosition(player.position);

                // 3. Chạy thuật toán tìm đường
                // 3. Run pathfinding algorithm
                List<Vector2> path = PathFinding.GetShortestPath(startNode);

                // 4. Vẽ đường đi
                // 4. Draw the path
                DebugDrawingBatcher.Instance.DrawPath(path, Color.red);
            }
        }
    }
}
