using Graph.Algorithms.Helpers;
using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.SpanningTree;

public class KruskalAlgorithm : IGraphAlgorithm
{
    public string Name => "kruskal";

    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
    {
        var unionFind = new UnionFind(graph.Nodes.Select(n => n.Id));
        var edges = graph.Edges.OrderBy(e => e.Weight).ToList();
        var tree = new List<Edge>();
        double totalCost = 0;
        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;
        foreach(Edge edge in edges)
        {
            if (unionFind.Connected(edge.SourceId, edge.TargetId))
                continue;

            tree.Add(edge);
            totalCost += edge.Weight;
            executionSteps.Add(new ExecutionStep
            {
                Order = stepOrder++,
                Action = "SpanningTreeEdge",
                SourceNodeId = edge.SourceId,
                TargetNodeId = edge.TargetId,
                Weight = edge.Weight
            });
            unionFind.Union(edge.SourceId, edge.TargetId);
        }

        if (tree.Count != graph.Nodes.Count - 1)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph is not connected. Kruskal cannot build a spanning tree.",
                VisitedNodes = graph.Nodes.Select(n => n.Id).ToList(),
                VisitedEdges = tree,
                SpanningTree = tree,
                ExecutionSteps = executionSteps,
                TotalCost = totalCost
            };
        }

        return new GraphResult
        {
            Success = true,
            Message = "Minimun Spanning Tree build successfully",
            VisitedNodes = graph.Nodes.Select(n => n.Id)
                                        .ToList(),
            VisitedEdges = tree,
            SpanningTree = tree,
            ExecutionSteps = executionSteps,
            TotalCost = totalCost
        };
    }
}