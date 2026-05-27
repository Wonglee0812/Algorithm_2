using System.Collections.Generic;
using UnityEngine;

public class DebugDrawingBatcher : MonoBehaviour
{
    //Singleton
    public static DebugDrawingBatcher Instance { get; private set; }
    //Drawing lits
    private Dictionary<Color, List<RectInt>> _currentDrawRect = new Dictionary<Color, List<RectInt>>();
    private Dictionary<Color, List<Vector3>> _currentDrawGraph = new Dictionary<Color, List<Vector3>>();
    private Dictionary<Color, List<(Vector3, Vector3)>> _currentDrawGraphLine = new Dictionary<Color, List<(Vector3, Vector3)>>();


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
    public void DrawDebugGraph(Color color, List<Vector3> drawCall, List<(Vector3, Vector3)> line)
    {
        _currentDrawGraph[color] = drawCall;
        _currentDrawGraphLine[color] = line;
        Debug.Log("Cập nhật graph");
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

        if (_currentDrawGraph == null || _currentDrawGraphLine == null || _currentDrawGraph.Count <= 0 || _currentDrawGraphLine.Count <= 0) return;
            Debug.Log("Vẽ");

            foreach (var K in _currentDrawGraph)
            {
                Gizmos.color = K.Key;
                foreach (var point in K.Value)
                {
                    Gizmos.DrawWireSphere(point, 1);
                }
            }
            foreach (var K in _currentDrawGraphLine)
            {
                Gizmos.color = K.Key;
                foreach (var line in K.Value)
                {
                    Gizmos.DrawLine(line.Item1, line.Item2);
                }
            }
    }
}