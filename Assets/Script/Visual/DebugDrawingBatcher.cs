using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class DebugDrawingBatcher : MonoBehaviour
{
    #region Set up
    //Singleton
    public static DebugDrawingBatcher Instance { get; private set; }
    //Creaet draw commands
    private struct CubeCMD { public Vector3 center, size; public Color color; public string tag; };
    private struct SphereCMD { public Vector3 center; public float radius; public Color color; public string tag; };
    private struct LineCMD { public Vector3 start, end; public Color color; public string tag; };
    private struct TextCMD { public Vector3 pos; public string text; public Color color; public string tag; };
    //Waiting list
    private List<CubeCMD> cubes = new List<CubeCMD>();
    private List<SphereCMD> spheres = new List<SphereCMD>();
    private List<LineCMD> lines = new List<LineCMD>();
    private List<TextCMD> texts = new List<TextCMD>();
    #endregion

    #region Input Function
    /// <summary>
    /// Function use to draw cube
    /// </summary>
    /// <param name="center"></param>
    /// <param name="size"></param>
    /// <param name="color"></param>
    public void DrawCube(Vector3 center, Vector3 size, Color color, string tag = "Default") => cubes.Add(new CubeCMD { center = center, size = size, color = color, tag = tag });
    /// <summary>
    /// Functio use to draw sphere
    /// </summary>
    /// <param name="center"></param>
    /// <param name="radius"></param>
    /// <param name="color"></param>
    public void DrawSphere(Vector3 center, float radius, Color color, string tag = "Default") => spheres.Add(new SphereCMD { center = center, radius = radius, color = color, tag = tag });
    /// <summary>
    /// Functio use to draw line
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="color"></param>
    public void DrawLine(Vector3 start, Vector3 end, Color color, string tag = "Default") => lines.Add(new LineCMD { start = start, end = end, color = color, tag = tag });
    /// <summary>
    /// Function use to draw text
    /// </summary>
    /// <param name="position"></param>
    /// <param name="text"></param>
    /// <param name="color"></param>
    public void DrawText(Vector3 position, string text, Color color, string tag = "Default") => texts.Add(new TextCMD { pos = position, text = text, color = color, tag = tag });
    /// <summary>
    /// This function is used to delete the current batcher.
    /// </summary>
    public void ClearBatcher()
    {
        cubes.Clear();
        spheres.Clear();
        lines.Clear();
        texts.Clear();
    }
    /// <summary>
    /// Function clear by specific Tag group
    /// </summary>
    public void ClearBatcher(string tag)
    {
        cubes.RemoveAll(c => c.tag == tag);
        spheres.RemoveAll(s => s.tag == tag);
        lines.RemoveAll(l => l.tag == tag);
        texts.RemoveAll(t => t.tag == tag);
    }    
    #endregion



    #region Implementation function
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    private void OnDrawGizmos()
    {
        //Draw all cube
        foreach (var c in cubes)
        {
            Gizmos.color = c.color;
            Gizmos.DrawWireCube(c.center, c.size);
        }

        //Draw all sphere
        foreach (var s in spheres)
        {
            Gizmos.color = s.color;
            Gizmos.DrawWireSphere(s.center, s.radius);
        }

        //Draw all lines 
        foreach (var l in lines)
        {
            Gizmos.color = l.color;
            Gizmos.DrawLine(l.start, l.end);
        }

        //Draw all texts
#if UNITY_EDITOR
        GUIStyle style = new GUIStyle();
        style.fontSize = 11;
        style.alignment = TextAnchor.MiddleCenter;
        style.fontStyle = FontStyle.Bold;

        foreach (var t in texts)
        {
            style.normal.textColor = t.color;
            Handles.Label(t.pos, t.text, style);
        }
#endif
    }
    #endregion

}



//    //Drawing lits
//    private Dictionary<Color, List<RectInt>> _currentDrawRect = new Dictionary<Color, List<RectInt>>();
//    private Dictionary<Color, Graph<RectInt>> _currentDrawGraph = new Dictionary<Color, Graph<RectInt>>();
//    private Dictionary<Color, HashSet<Vector2>> _currentDrawNode = new Dictionary<Color, HashSet<Vector2>>();
//    private Dictionary<Color, Vector2> _currentDrawSingleNode = new Dictionary<Color, Vector2>();
//    private Dictionary<Color, List<Vector2>> _currentDrawPath = new Dictionary<Color, List<Vector2>>();
//    private Dictionary<Vector3, int> _debugMarchingIDs = new Dictionary<Vector3, int>();
//    private int[,] _gridReference;
//    private RectInt _gridBoundReference;



//    /// <summary>
//    /// Dùng vẽ cho rectInt
//    /// </summary>
//    /// <param name="color"></param>
//    /// <param name="drawCall"></param>
//    public void DrawDebugRect(Color color, List<RectInt> drawCall)
//    {
//        _currentDrawRect[color] = drawCall;
//    }
//    /// <summary>
//    /// Dùng vẽ cho graph
//    /// </summary>
//    /// <param name="color"></param>
//    /// <param name="drawCall"></param>
//    /// <param name="line"></param>
//    public void DrawDebugGraph(Color color, Graph<RectInt> drawcall)
//    {
//        _currentDrawGraph[color] = drawcall;
//    }
//    /// <summary>
//    /// Dùng để vẽ debug marching square
//    /// </summary>
//    /// <param name="position"></param>
//    /// <param name="id"></param>
//    public void DrawMarchingText(Vector3 position, int id)
//    {
//        _debugMarchingIDs[position] = id;
//    }
//    /// <summary>
//    /// Dùng để vẽ debug grid
//    /// </summary>
//    /// <param name="position"></param>
//    /// <param name="value"></param>
//    public void DrawGrid(int[,] grid, RectInt bound)
//    {
//        _gridReference = grid;
//        _gridBoundReference = bound;
//    }
//    /// <summary>
//    /// Dùng để vẽ List node
//    /// </summary>
//    /// <param name="node"></param>
//    /// <param name="color"></param>
//    public void DrawNode(HashSet<Vector2> node, Color color)
//    {
//        _currentDrawNode[color] = node;
//    }
//    /// <summary>
//    /// Dùng để vẽ single node
//    /// </summary>
//    /// <param name="node"></param>
//    /// <param name="color"></param>
//    public void DrawSingleNode(Vector2 node, Color color)
//    {
//        _currentDrawSingleNode[color] = node;
//    }
//    public void DrawPath(List<Vector2> path, Color color)
//    {
//        _currentDrawPath[color] = path;
//    }


//    /// <summary>
//    /// Xóa toàn bộ batcher hiện tại
//    /// </summary>
//    public void ClearBatcher()
//    {
//        _currentDrawRect.Clear();
//        _currentDrawGraph.Clear();
//        _debugMarchingIDs.Clear();
//        _gridReference = null;
//    }

//    private void OnDrawGizmos()
//    {
//        //Use to draw a box such as room and door.
//        if (_currentDrawRect == null || _currentDrawRect.Count <= 0) return;
//        foreach (var K in _currentDrawRect)
//        {
//            Gizmos.color = K.Key;
//            foreach (var cRect in K.Value)
//            {
//                Vector3 center = new Vector3(cRect.xMin + (cRect.width / 2f), 0, cRect.yMin + (cRect.height / 2f));
//                Vector3 size = new Vector3(cRect.width, 0, cRect.height);
//                Gizmos.DrawWireCube(center, size);
//            }
//        }

//        //Use to draw graph node and edge
//        if (_currentDrawGraph == null || _currentDrawGraph.Count <= 0) return;
//        foreach (var K in _currentDrawGraph)
//        {
//            Gizmos.color = K.Key;
//            var graph = K.Value;

//            if (graph == null) continue;

//            foreach (var node in graph.GetGraph())
//            {
//                Vector3 pos = new Vector3(node.xMin + (node.width / 2f), 0, node.yMin + (node.height / 2f));
//                Gizmos.DrawWireSphere(pos, 1);

//            }

//            foreach (var edge in graph.GetEdges())
//            {
//                Vector3 p1 = new Vector3(edge.Item1.center.x, 0, edge.Item1.center.y);
//                Vector3 p2 = new Vector3(edge.Item2.center.x, 0, edge.Item2.center.y);
//                Gizmos.DrawLine(p1, p2);
//            }
//        }

//        //Use to draw node
//        if (_currentDrawNode == null || _currentDrawNode.Count <= 0) return;
//        foreach (var K in _currentDrawNode)
//        {
//            Gizmos.color = K.Key;
//            var node = K.Value;
//            if (node == null) continue;
//            foreach (var n in node)
//            {
//                Vector3 pos = new Vector3(n.x, 0.5f, n.y);
//                Gizmos.DrawWireSphere(pos, 0.2f);
//            }
//        }

//        //Use to draw single node
//        if (_currentDrawSingleNode == null || _currentDrawSingleNode.Count <= 0) return;
//        foreach (var K in _currentDrawSingleNode)
//        {
//            Gizmos.color = K.Key;
//            var node = K.Value;
//            if (node == null) continue;
//            Vector3 pos = new Vector3(node.x, 0.5f, node.y);
//            Gizmos.DrawWireSphere(pos, 0.2f);
//        }


//        //Use to draw single node
//        if (_currentDrawPath == null || _currentDrawPath.Count <= 0) return;
//        foreach (var K in _currentDrawPath)
//        {
//            Gizmos.color = K.Key;
//            var pathList = K.Value;
//            if (pathList == null || pathList.Count < 2) continue;

//            for (int i = 0; i < pathList.Count - 1; i++)
//            {
//                Vector2 currentPoint = pathList[i];
//                Vector2 nextPoint = pathList[i + 1];

//                Vector3 startPos = new Vector3(currentPoint.x, 0.5f, currentPoint.y);
//                Vector3 endPos = new Vector3(nextPoint.x, 0.5f, nextPoint.y);
//                Gizmos.DrawLine(startPos, endPos);
//            }

//        }



//#if UNITY_EDITOR //Using editor to prevent crash or bug when build game
//        //Use to draw grid and marching square
//        if (_debugMarchingIDs != null && _debugMarchingIDs.Count > 0)
//        {
//            //Customize text color and size
//            GUIStyle style = new GUIStyle();
//            style.normal.textColor = Color.black;
//            style.fontSize = 11;
//            style.fontStyle = FontStyle.Bold;
//            style.alignment = TextAnchor.MiddleCenter; //Center the text

//            foreach (var kvp in _debugMarchingIDs)
//            {
//                // Rebuild Vector3 từ key
//                Vector3 pos = new Vector3(kvp.Key.x, 0, kvp.Key.z);
//                Handles.Label(pos, kvp.Value.ToString(), style);
//            }
//        }

//        if (_gridReference != null)
//        {
//            GUIStyle style = new GUIStyle();
//            style.normal.textColor = Color.black;
//            style.fontSize = 11;
//            style.fontStyle = FontStyle.Bold;
//            style.alignment = TextAnchor.MiddleCenter;

//            // Tự động quét mảng grid gốc mỗi frame / Automatically scan the raw grid array every frame
//            for (int x = 0; x < _gridReference.GetLength(0); x++)
//            {
//                for (int y = 0; y < _gridReference.GetLength(1); y++)
//                {
//                    int value = _gridReference[x, y];
//                    Vector3 pos = new Vector3(x + _gridBoundReference.xMin + 0.5f, 0, y + _gridBoundReference.yMin + 0.5f);
//                    UnityEditor.Handles.Label(pos, value.ToString(), style);
//                }
//            }
//        }
//#endif
