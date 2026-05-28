using System.Collections.Generic;
using UnityEngine;

public class DebugDrawingBatcher : MonoBehaviour
{
    //Singleton
    public static DebugDrawingBatcher Instance { get; private set; }
    //Drawing lits
    private Dictionary<Color, List<RectInt>> _currentDrawRect = new Dictionary<Color, List<RectInt>>();
    private Dictionary<Color, Graph<RectInt>> _currentDrawGraph = new Dictionary<Color, Graph<RectInt>>();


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
    /// Xóa toàn bộ batcher hiện tại
    /// </summary>
    public void ClearBatcher()
    {
        _currentDrawRect.Clear();
        _currentDrawGraph.Clear();
    }    

    private void OnDrawGizmos()
    {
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
    }
}