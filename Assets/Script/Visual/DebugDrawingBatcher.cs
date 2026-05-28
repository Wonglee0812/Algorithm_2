using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class DebugDrawingBatcher : MonoBehaviour
{
    //Singleton
    public static DebugDrawingBatcher Instance { get; private set; }
    //Drawing lits
    private Dictionary<Color, List<RectInt>> _currentDrawRect = new Dictionary<Color, List<RectInt>>();
    private Dictionary<Color, Graph<RectInt>> _currentDrawGraph = new Dictionary<Color, Graph<RectInt>>();
    private Dictionary<Vector2Int, int> _debugMarchingIDs = new Dictionary<Vector2Int, int>();

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }    
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    /// <summary>
    /// Dùng vẽ cho rectInt
    /// </summary>
    /// <param name="color"></param>
    /// <param name="drawCall"></param>
    public void DrawDebugRect(Color color, List<RectInt> drawCall)
    {
        _currentDrawRect[color] = drawCall;
    }
    /// <summary>
    /// Dùng vẽ cho graph
    /// </summary>
    /// <param name="color"></param>
    /// <param name="drawCall"></param>
    /// <param name="line"></param>
    public void DrawDebugGraph(Color color, Graph<RectInt> drawcall)
    {
        _currentDrawGraph[color] = drawcall;
    }
    public void DrawMarchingText(Vector3 position, int id)
    {
        // Convert sang int key để tránh floating point error
        Vector2Int key = new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.z));
        _debugMarchingIDs[key] = id;
    }
    /// <summary>
    /// Xóa toàn bộ batcher hiện tại
    /// </summary>
    public void ClearBatcher()
    {
        _currentDrawRect.Clear();
        _currentDrawGraph.Clear();
        _debugMarchingIDs.Clear();
    }    

    private void OnDrawGizmos()
    {
        //Use to draw a box such as room and door.
        if(_currentDrawRect == null || _currentDrawRect.Count <= 0) return;
        foreach(var K in _currentDrawRect)
        {
            Gizmos.color = K.Key;
            foreach(var cRect in K.Value)
            {
                    Vector3 center = new Vector3(cRect.xMin + (cRect.width / 2f), 0,cRect.yMin + (cRect.height / 2f));
                    Vector3 size = new Vector3(cRect.width, 0,cRect.height);
                    Gizmos.DrawWireCube(center, size);
            }    
        }
        //Use to draw graph node and edge
        if (_currentDrawGraph == null || _currentDrawGraph.Count <= 0) return;
        foreach (var K in _currentDrawGraph)
        {
            Gizmos.color = K.Key;
            var graph = K.Value;

            if(graph == null) continue;

            foreach(var node in graph.GetGraph())
            {
                Vector3 pos = new Vector3(node.xMin + (node.width / 2f), 0, node.yMin + (node.height / 2f));
                Gizmos.DrawWireSphere(pos, 1);

            } 
            
            foreach(var edge in graph.GetEdges())
            {
                Vector3 p1 = new Vector3(edge.Item1.center.x, 0, edge.Item1.center.y);
                Vector3 p2 = new Vector3(edge.Item2.center.x, 0, edge.Item2.center.y);
                Gizmos.DrawLine(p1, p2);
            }    
        }

#if UNITY_EDITOR
        if (_debugMarchingIDs != null && _debugMarchingIDs.Count > 0)
        {
            // Tùy chỉnh màu sắc và kích cỡ chữ / Customize text color and size
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.red;
            style.fontSize = 14;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter; // Canh giữa chữ / Center the text

            foreach (var kvp in _debugMarchingIDs)
            {
                // Rebuild Vector3 từ key
                Vector3 pos = new Vector3(kvp.Key.x, 0, kvp.Key.y);
                Handles.Label(pos, kvp.Value.ToString(), style);
            }
        }
#endif
    }
}