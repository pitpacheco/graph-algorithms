using System.ComponentModel;
using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Analysis;

public class CycleDetectionAlgorithm : IGraphAlgorithm
{
    public string Name => "cycle";

    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
    {
        if (graph.Nodes.Count == 0)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph is empty."
            };
        }

        var visited = new HashSet<string>();
        var recursionStack = new HashSet<string>();

        foreach (var node in graph.Nodes)
        {
            if (!visited.Contains(node.Id))
            {
                if (HasCycle(graph, node.Id, visited, recursionStack))
                {
                    return new GraphResult
                    {
                        Success = true,
                        Message = "Cycle detected."
                    };
                }
            }
        }

        return new GraphResult
        {
            Success = true,
            Message = "No cycles detected."
        };
    }

    private bool HasCycle(GraphModel graph, string current, HashSet<string> visited, HashSet<string> recursionStack)
    {
        visited.Add(current);
        recursionStack.Add(current);

        var neighbors = graph.Edges.Where(e => e.SourceId == current);

        foreach (var edge in neighbors)
        {
            var neighbor = edge.TargetId;
            if (!visited.Contains(neighbor))
            {
                if (HasCycle(graph, neighbor, visited, recursionStack))
                {
                    return true;
                } 
            }else if (recursionStack.Contains(neighbor))
            {
                return true;
            }
        }

        recursionStack.Remove(current);
        return false;
    }
}