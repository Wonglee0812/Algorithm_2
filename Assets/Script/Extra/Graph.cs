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

    public void AddNode(T node)
    {
        if (!adjacencyList.ContainsKey(node))
        {
            adjacencyList[node] = new List<T>();
        }
    }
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
       
    public void RemoveGraph()
    {
        adjacencyList.Clear();
    }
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
    public List<T> GetNeighbors(T node)
    {
        if (!adjacencyList.ContainsKey(node))
        {
            Debug.Log("Node does not exist in the graph");
        }
        return adjacencyList[node];
    }

    public List<T> GetGraph()
    {
        return new List<T>(adjacencyList.Keys);
    }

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
}
