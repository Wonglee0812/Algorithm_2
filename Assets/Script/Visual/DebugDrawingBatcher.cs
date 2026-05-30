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
    private Dictionary<Vector3, int> _debugMarchingIDs = new Dictionary<Vector3, int>();
    private int[,] _gridReference;
    private RectInt _gridBoundReference;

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
    /// <summary>
    /// Dùng để vẽ debug marching square
    /// </summary>
    /// <param name="position"></param>
    /// <param name="id"></param>
    public void DrawMarchingText(Vector3 position, int id)
    {
        _debugMarchingIDs[position] = id;
    }
    /// <summary>
    /// Dùng để vẽ debug grid
    /// </summary>
    /// <param name="position"></param>
    /// <param name="value"></param>
    public void DrawGrid(int[,] grid, RectInt bound)
    {
        _gridReference = grid;
        _gridBoundReference = bound;
    }
    /// <summary>
    /// Xóa toàn bộ batcher hiện tại
    /// </summary>
    public void ClearBatcher()
    {
        _currentDrawRect.Clear();
        _currentDrawGraph.Clear();
        _debugMarchingIDs.Clear();
        _gridReference = null;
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


#if UNITY_EDITOR //Using editor to prevent crash or bug when build game
        //Use to draw grid and marching square
        if (_debugMarchingIDs != null && _debugMarchingIDs.Count > 0)
        {
            //Customize text color and size
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.black;
            style.fontSize = 11;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter; //Center the text

            foreach (var kvp in _debugMarchingIDs)
            {
                // Rebuild Vector3 từ key
                Vector3 pos = new Vector3(kvp.Key.x + 1f, 0, kvp.Key.z + 1f);
                Handles.Label(pos, kvp.Value.ToString(), style);
            }
        }

        if (_gridReference != null)
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.black;
            style.fontSize = 11;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;

            // Tự động quét mảng grid gốc mỗi frame / Automatically scan the raw grid array every frame
            for (int x = 0; x < _gridReference.GetLength(0); x++)
            {
                for (int y = 0; y < _gridReference.GetLength(1); y++)
                {
                    int value = _gridReference[x, y];
                    Vector3 pos = new Vector3(x + _gridBoundReference.xMin + 0.5f, 0, y + _gridBoundReference.yMin + 0.5f);
                    UnityEditor.Handles.Label(pos, value.ToString(), style);
                }
            }
        }
#endif
    }
}