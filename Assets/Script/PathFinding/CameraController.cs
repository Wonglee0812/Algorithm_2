using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Reference")]
    [HideInInspector]
    public GameObject player;
    [HideInInspector]
    public DungeonData data;
    [HideInInspector]
    public PathFindingMode pathFindingMode;
    [HideInInspector]
    public DungeonGeneratorControl Dungeoncontroller;
    [Header("Movement Settings")]
    [SerializeField] private bool isFollow;
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private float Height = 30f;
    [Header("Rotation & Game Feel (Tilt)")]
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 20f, -10f);
    [SerializeField] private Vector3 defaultRotation = new Vector3(60f, 0f, 0f);
    [SerializeField] private float tiltMultiplier = 0.5f;
    [SerializeField] private float maxTiltAngle = 8f;
    [SerializeField] private float rotationSmoothTime = 0.1f;
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private float currentPitchVelocity;
    private float currentRollVelocity;
    private float currentPitch;
    private float currentRoll;
    private void Start()
    {
        targetPosition = transform.position;
        targetPosition.y = Mathf.Clamp(targetPosition.y, 0, Height);
        transform.rotation = Quaternion.Euler(defaultRotation);

        currentPitch = defaultRotation.x;
        currentRoll = defaultRotation.z;

    }
    private void Update()
    {
        OnClick();
    }
    private void LateUpdate()
    {
        if (isFollow)
        {
            FollowControl();
        }
        else
        {
            MovementControl();
        }
    }

    private void OnClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            data = Dungeoncontroller.GetData();
            Vector2 targetPos = new Vector2();
            Vector2 startPos = new Vector2();
            List<Vector2> path = new List<Vector2>();

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                if (data == null || data.pathNodes == null || data.pathNodes.Count == 0) return;
                startPos = PathFinding.GetClosestPosition(player.transform.position, data.pathNodes);
                targetPos = PathFinding.GetClosestPosition(hit.point, data.pathNodes);
                if(Dungeoncontroller.GetMode() == PathFindingMode.BFS)
                {
                    path = PathFinding.GetShortestPathBFS(startPos, targetPos, data.pathNodes);
                    Debug.Log("Finding logic: BFS");

                }
                else if(Dungeoncontroller.GetMode() == PathFindingMode.AStar)
                {
                    path = PathFinding.GetShorestPathAStar(startPos, targetPos, data.pathNodes);
                    Debug.Log("Finding logic: A*");

                }
                DebugDraw(path);
                player.GetComponent<PlayerController>().PlayerMoveControl(path);
            }    
        }
    }
    /// <summary>
    /// Camera movement control
    /// </summary>
    private void MovementControl()
    {
        Vector2 dir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector3 moveDelta = new Vector3(dir.x, 0f, dir.y) * (moveSpeed * Time.deltaTime);
        targetPosition += moveDelta;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);

        float velocityX = currentVelocity.x;
        float velocityZ = currentVelocity.z;

        float targetPitch = defaultRotation.x - Mathf.Clamp(velocityZ * tiltMultiplier, -maxTiltAngle, maxTiltAngle);
        float targetRoll = defaultRotation.z - Mathf.Clamp(velocityX * tiltMultiplier, -maxTiltAngle, maxTiltAngle);

        currentPitch = Mathf.SmoothDampAngle(currentPitch, targetPitch, ref currentPitchVelocity, rotationSmoothTime);
        currentRoll = Mathf.SmoothDampAngle(currentRoll, targetRoll, ref currentRollVelocity, rotationSmoothTime);

        transform.rotation = Quaternion.Euler(currentPitch, defaultRotation.y, currentRoll);
    }

    private void FollowControl()
    {
        Vector3 targetPosi = player.transform.position + followOffset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosi, ref currentVelocity, smoothTime);
        Vector3 directionToPlayer = player.transform.position - transform.position;
        if (directionToPlayer != Vector3.zero)
        {
            // [VN] Tìm góc xoay lý tưởng để nhìn thẳng vào Player
            // [EN] Find the ideal rotation to look straight at the Player
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

            // [VN] Dùng Slerp để chuyển đổi mượt mà từ góc xoay hiện tại sang góc xoay lý tưởng
            // [EN] Use Slerp to smoothly transition from current rotation to the ideal rotation
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5 * Time.fixedDeltaTime);
        }
    }    


    /// <summary>
    /// Draw debug graphs based on calculated values.
    /// </summary>
    private void DebugDraw(List<Vector2> path)
    {
        DebugDrawingBatcher.Instance.ClearBatcher("path");
        for (int i = 0; i < path.Count - 1; i++)
        {
            Vector3 p1 = new Vector3(path[i].x,0.5f, path[i].y);
            Vector3 p2 = new Vector3(path[i + 1].x, 0.5f, path[i + 1].y);

            DebugDrawingBatcher.Instance.DrawSphere(p1, 0.2f, Color.red, "path");
            DebugDrawingBatcher.Instance.DrawSphere(p2, 0.2f, Color.red, "path");
            DebugDrawingBatcher.Instance.DrawLine(p1, p2, Color.red, "path");
        }
    }    
}
