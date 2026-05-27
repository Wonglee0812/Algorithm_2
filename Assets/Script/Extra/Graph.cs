using System.Collections.Generic;
using UnityEngine;

public class Graph<T>
{
    private Dictionary<T, List<T>> adjacencyList; //Danh sách graph của các phòng liền kề nhau
    //Khởi tạo
    public Graph()
    {
        adjacencyList = new Dictionary<T, List<T>>();
    }
    /// <summary>
    /// Thêm node vào graph
    /// </summary>
    /// <param name="node"></param>
    public void AddNode(T node)
    {
        if (!adjacencyList.ContainsKey(node))
        {
            adjacencyList[node] = new List<T>();
        }
    }
    /// <summary>
    /// Xóa node ra khỏi graph
    /// </summary>
    /// <param name="node"></param>
    public void RemoveNode(T node)
    {
        if (!adjacencyList.ContainsKey(node))
        {
            Debug.Log("Node does not exist");
            return;
        }
        foreach (T neighbour in adjacencyList[node])
        {
            adjacencyList[neighbour].Remove(node);
        }
        adjacencyList.Remove(node);

    }
    /// <summary>
    /// Xóa toàn bộ graph
    /// </summary>
    public void RemoveGraph()
    {
        adjacencyList.Clear();
    }
    /// <summary>
    /// Thêm hàng xóm
    /// </summary>
    /// <param name="fromNode"></param>
    /// <param name="toNode"></param>
    public void AddEdge(T fromNode, T toNode)
    {
        if (!adjacencyList.ContainsKey(fromNode) || !adjacencyList.ContainsKey(toNode))
        {
            Debug.Log("One or both nodes do not exist");
            return;
        }
        adjacencyList[fromNode].Add(toNode);
        adjacencyList[toNode].Add(fromNode);
    }
    /// <summary>
    /// Lấy những hàng xóm của node
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    public List<T> GetNeighbors(T node)
    {
        if (!adjacencyList.ContainsKey(node))
        {
            Debug.Log("Node does not exist in the graph");
        }
        return adjacencyList[node];
    }
    /// <summary>
    /// Lấy danh sách các node hiện tại
    /// </summary>
    /// <returns></returns>
    public List<T> GetGraph()
    {
        return new List<T>(adjacencyList.Keys);
    }
    /// <summary>
    /// Lấy danh sách toàn bộ edges hiện tại
    /// </summary>
    /// <returns></returns>
    public List<(T, T)> GetEdges()
    {
        List<(T, T)> edges = new List<(T, T)>();
        foreach (var node in adjacencyList.Keys)
        {
            foreach (var neighbor in adjacencyList[node])
            {
                if (node.GetHashCode() < neighbor.GetHashCode())
                {
                    edges.Add((node, neighbor));
                }
            }
        }
        return edges;
    }
    /// <summary>
    /// Dùng 1 node để tìm kiếm các neighbor cũ
    /// </summary>
    /// <returns></returns>
    public List<T> GetNeighbourFromNode(T node)
    {
        return new List<T>();
    }
}
