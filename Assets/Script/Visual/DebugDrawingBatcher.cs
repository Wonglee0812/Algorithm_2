using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Experimental.GraphView;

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
    private Dictionary<Color, HashSet<Vector2>> _currentDrawNode = new Dictionary<Color, HashSet<Vector2>>();
    private Dictionary<Color, Vector2> _currentDrawSingleNode = new Dictionary<Color, Vector2>();
    private Dictionary<Color, List<Vector2>> _currentDrawPath = new Dictionary<Color, List<Vector2>>();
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
    /// Dùng để vẽ List node
    /// </summary>
    /// <param name="node"></param>
    /// <param name="color"></param>
    public void DrawNode(HashSet<Vector2> node, Color color)
    {
        _currentDrawNode[color] = node;
    }    
    /// <summary>
    /// Dùng để vẽ single node
    /// </summary>
    /// <param name="node"></param>
    /// <param name="color"></param>
    public void DrawSingleNode(Vector2 node, Color color)
    {
        _currentDrawSingleNode[color] = node;
    }
    public void DrawPath(List<Vector2> path, Color color)
    {
        _currentDrawPath[color] = path;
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

        //Use to draw node
        if (_currentDrawNode == null || _currentDrawNode.Count <= 0) return;
        foreach (var K in _currentDrawNode)
        {
            Gizmos.color = K.Key;
            var node = K.Value;
            if (node == null) continue;
            foreach(var n in node)
            {
                Vector3 pos = new Vector3(n.x, 0.5f,n.y);
                Gizmos.DrawWireSphere(pos, 0.2f);
            }    
        }

        //Use to draw single node
        if (_currentDrawSingleNode == null || _currentDrawSingleNode.Count <= 0) return;
        foreach (var K in _currentDrawSingleNode)
        {
            Gizmos.color = K.Key;
            var node = K.Value;
            if (node == null) continue;
                Vector3 pos = new Vector3(node.x, 0.5f, node.y);
                Gizmos.DrawWireSphere(pos, 0.2f);
        }


        //Use to draw single node
        if (_currentDrawPath == null || _currentDrawPath.Count <= 0) return;
        foreach (var K in _currentDrawPath)
        {
            Gizmos.color = K.Key;
            var pathList = K.Value;
            if (pathList == null || pathList.Count < 2) continue;

            for (int i = 0; i < pathList.Count - 1; i++)
            {
                Vector2 currentPoint = pathList[i];
                Vector2 nextPoint = pathList[i + 1];

                Vector3 startPos = new Vector3(currentPoint.x, 0.5f, currentPoint.y);
                Vector3 endPos = new Vector3(nextPoint.x, 0.5f, nextPoint.y);
                Gizmos.DrawLine(startPos, endPos);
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