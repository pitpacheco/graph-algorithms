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
        var visitedEdges = new List<Edge>();
        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;
        double totalCost = 0;
        visited.Add(startNodeId);
        executionSteps.Add(new ExecutionStep
        {
           Order = stepOrder++,
           Action = "VisitedNode",
           NodeId = startNodeId 
        });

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
            visitedEdges.Add(edge);
            totalCost += edge.Weight;
            executionSteps.Add(new ExecutionStep
            {
                Order = stepOrder++,
                Action = "RelaxEdge",
                SourceNodeId = edge.SourceId,
                TargetNodeId = edge.TargetId,
                Weight = edge.Weight
            });

            visited.Add(edge.TargetId);
            executionSteps.Add(new ExecutionStep
            {
                Order = stepOrder++,
                Action = "VisitedNode",
                NodeId = edge.TargetId
            });

            var neighbors = graph.Edges.Where(e => e.SourceId == edge.TargetId);

            foreach(var neighbor in neighbors)
            {
                if(!visited.Contains(neighbor.TargetId))
                {
                    queue.Enqueue(neighbor, neighbor.Weight);
                }
            }
        }

        if (visited.Count != graph.Nodes.Count)
        {
            return new GraphResult
            {
              Success = false,
              Message = "The graph is not connected. Prim cannot build a spanning tree.",
              VisitedNodes = visited.ToList(),
              SpanningTree = tree,
              TotalCost = totalCost  
            };
        }

        return new GraphResult
        {
            Success = true,
            Message = "Minimum Spanning Tree build successfully",
            VisitedNodes = visited.ToList(),
            VisitedEdges =visitedEdges,
            SpanningTree = tree,
            ExecutionSteps = executionSteps,
            TotalCost = totalCost
        };
    }
}