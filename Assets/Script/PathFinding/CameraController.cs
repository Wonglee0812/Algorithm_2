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
        if(Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if(Physics.Raycast(ray,out hit, Mathf.Infinity))
            {
                Debug.Log(hit.point);
                PathFinding.GetClosestPosition(hit.point);
                List<Vector2> path = PathFinding.GetShortestPath(new Vector2(player.position.x, player.position.z));
                DebugDrawingBatcher.Instance.DrawPath(path, Color.red);
                
            }
        }
    }
}
