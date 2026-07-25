using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Traversal;

public class BreadthFirstSearchAlgorithm : IGraphAlgorithm
{
    public string  Name => "bfs";
    public GraphResult Execute(
        GraphModel graph, 
        string startNodeId, 
        string? goalNodeId = null
    )
    {
        var result = new GraphResult();
        var visited = new HashSet<string>();
        var queue = new Queue<string>();
        if (!graph.Nodes.Any(n => n.Id == startNodeId))
        {
            return new GraphResult
            {
                Success = false,
                Message = $"Start node {startNodeId} not found in the graph."
            };
        }
        visited.Add(startNodeId);
        queue.Enqueue(startNodeId);
        while(queue.Count > 0)
        {
            var current = queue.Dequeue();
            result.VisitedNodes.Add(current);

            if (goalNodeId != null && current == goalNodeId)
            {
                result.Success = true;
                result.Message = $"Goal node {goalNodeId} found after visiting {result.VisitedNodes.Count} nodes.";
                return result;
            }

            var neighbors = graph.Edges
                  .Where(e => e.SourceId == current)
                  .Select(e => e.TargetId);
            foreach (var neighbor in neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
        result.Success = true;
        result.Message = $"Breadth-first search completed. Visited {result.VisitedNodes.Count} nodes.";
        return result;
    }
}