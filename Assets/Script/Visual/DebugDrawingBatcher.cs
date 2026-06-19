using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using Unity.VisualScripting;



#if UNITY_EDITOR
using UnityEditor;
#endif

public class DebugDrawingBatcher : MonoBehaviour
{
    #region Set up
    //Singleton
    public static DebugDrawingBatcher Instance { get; private set; }
    //Define struct types for drawing commands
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
    ///Adds a sphere drawing command to the batch.
    /// </summary>
    /// <param name="center"></param>
    /// <param name="radius"></param>
    /// <param name="color"></param>
    public void DrawSphere(Vector3 center, float radius, Color color, string tag = "Default") => spheres.Add(new SphereCMD { center = center, radius = radius, color = color, tag = tag });
    /// <summary> 
    /// Adds a line drawing command to the batch. 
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
    /// Clears all stored drawing commands to refresh the frame.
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

}
    #endregion