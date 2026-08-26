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
        if (goalNodeId != null &&
            !graph.Nodes.Any(n => n.Id == goalNodeId))
        {
            return new GraphResult
            {
                Success = false,
                Message = $"Goal node {goalNodeId} not found in the graph."
            };
        }

        var previous = new Dictionary<string, string?>();
        foreach (var node in graph.Nodes)
        {
            previous[node.Id] = null;
        }

        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;

        visited.Add(startNodeId);
        queue.Enqueue(startNodeId);
        var visitedEdges = new List<Edge>();
        while(queue.Count > 0)
        {
            var current = queue.Dequeue();
            result.VisitedNodes.Add(current);

            executionSteps.Add(new ExecutionStep
            {
               Order = stepOrder++,
               Action = "VisitedNode",
               NodeId = current 
            });

            if (goalNodeId != null && current == goalNodeId)
            {
                break;
            }

            var neighbors = graph.Edges
                  .Where(e => e.SourceId == current)
                  .Select(e => e.TargetId);
            foreach (var neighbor in neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    visitedEdges.Add(
                        graph.Edges.First(e => e.SourceId == current
                                && e.TargetId == neighbor)
                    );
                    visited.Add(neighbor);
                    previous[neighbor] = current;
                    executionSteps.Add(new ExecutionStep
                    {
                        Order = stepOrder++,
                        Action = "RelaxEdge",
                        SourceNodeId = current,
                        TargetNodeId = neighbor
                    });
                    queue.Enqueue(neighbor);
                }
            }
        }
        var shortestPath = new List<string>();
        if (goalNodeId != null)
        {
            if(!visited.Contains(goalNodeId))
            {
                return new GraphResult
                {
                    Success = false,
                    Message = $"No path found from {startNodeId} to {goalNodeId}.",
                    VisitedNodes = result.VisitedNodes,
                    ExecutionSteps = executionSteps
                };
            }

            shortestPath = BuildShortestPath(previous, goalNodeId);
        }
        
        return new GraphResult
        {
            Success = true,
            Message = $"Breadth-first search completed. Visited {result.VisitedNodes.Count} nodes.",
            VisitedNodes = result.VisitedNodes,
            VisitedEdges = visitedEdges,
            ShortestPath = shortestPath,
            ExecutionSteps = executionSteps,
            TotalCost = shortestPath.Count > 0
                ? shortestPath.Count - 1
                : 0
        };
    }

    private List<string> BuildShortestPath(Dictionary<string, string?> previous, string goalNodeId)
    {
        var path = new List<string>();
        var current = goalNodeId;

        while (current != null)
        {
            path.Add(current);
            current = previous[current];
        }
        path.Reverse();
        return path;
    }
}