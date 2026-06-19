using System.Collections.Generic;
using UnityEngine;

public class Graph<T>
{
    private Dictionary<T, List<T>> adjacencyList; //Adjacency list storing connected rooms/nodes
    // Constructor
    public Graph()
    {
        adjacencyList = new Dictionary<T, List<T>>();
    }
    /// <summary>
    /// Adds a new independent node to the graph if it does not already exist.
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
    /// Removes a node and safely severs all connected edges from its neighbors.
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
    /// Clears the entire graph, removing all nodes and edges.
    /// </summary>
    public void RemoveGraph()
    {
        adjacencyList.Clear();
    }
    /// <summary>
    /// Creates an undirected edge connecting two existing nodes.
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
    /// Retrieves a list of all adjacent neighbors for a specific node.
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
    /// Retrieves a list of all nodes currently registered in the graph.
    /// </summary>
    /// <returns></returns>
    public List<T> GetGraph()
    {
        return new List<T>(adjacencyList.Keys);
    }
    /// <summary>
    /// Retrieves a list of all unique edges in the graph. Uses HashCode comparison to prevent duplicating undirected edges.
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
}
