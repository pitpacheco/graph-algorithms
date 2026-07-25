using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.SpanningTree;

public class PrimAlgorithm : IGraphAlgorithm
{
    public string Name => "prim";

    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
    {
        if(!graph.Nodes.Any(n => n.Id == startNodeId))
        {
            return new GraphResult
            {
                Success = false,
                Message = $"Start node '{startNodeId}' was not found."
            };
        }

        var visited = new HashSet<string>();
        var queue = new PriorityQueue<Edge, double>();
        var tree = new List<Edge>();
        double totalCost = 0;
        visited.Add(startNodeId);

        foreach(var edge in graph.Edges.Where(e => e.SourceId == startNodeId))
        {
            queue.Enqueue(edge, edge.Weight);
        }

        while(queue.Count > 0)
        {
            var edge = queue.Dequeue();
            if (visited.Contains(edge.TargetId))
                continue;

            tree.Add(edge);
            totalCost += edge.Weight;

            visited.Add(edge.TargetId);

            var neighbors = graph.Edges.Where(e => e.SourceId == edge.TargetId);

            foreach(var neighbor in neighbors)
            {
                if(!visited.Contains(neighbor.TargetId))
                {
                    queue.Enqueue(neighbor, neighbor.Weight);
                }
            }
        }

        return new GraphResult
        {
            Success = true,
            Message = "Minimum Spanning Tree build successfully",
            SpanningTree = tree,
            TotalCost = totalCost
        };
    }
}