using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Reference")]
    public GameObject player;
    public DungeonData data;
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private float minHeight = 10f; // [VI] Zoom cận cảnh tối đa / [EN] Maximum zoom in
    [SerializeField] private float maxHeight = 30f; // [VI] Zoom xa tối đa / [EN] Maximum zoom out
    [Header("Rotation & Game Feel (Tilt)")]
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
        targetPosition.y = Mathf.Clamp(targetPosition.y, minHeight, maxHeight);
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
        MovementControl();
    }

    private void OnClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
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
                path = PathFinding.GetShortestPathBFS(startPos, targetPos, data.pathNodes);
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
