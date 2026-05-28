using System.Collections;
using UnityEngine;

public static class VisualDrawing
{
    #region Marching Square
    /// <summary>
    /// Marching Square logic use to fill all the wall in dungeon with
    /// </summary>
    /// <param name="data"></param>
    /// <param name="animationTime"></param>
    /// <returns></returns>
    public static IEnumerator MarchingSquare(DungeonData data, float animationTime)
    {
        yield return new WaitForSeconds(animationTime);
    }
    #endregion
    #region Flood Fill
    #endregion
}
