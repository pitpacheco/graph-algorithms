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
        foreach(Edge edge in edges)
        {
            if (unionFind.Connected(edge.SourceId, edge.TargetId))
                continue;

            tree.Add(edge);
            totalCost += edge.Weight;
            unionFind.Union(edge.SourceId, edge.TargetId);
        }

        return new GraphResult
        {
            Success = true,
            Message = "Minimun Spanning Tree build successfully",
            SpanningTree = tree,
            TotalCost = totalCost
        };
    }
}