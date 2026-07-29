using Graph.Core.Models;

namespace Graph.Algorithms.Helpers;

public static class GraphHelper
{
    public static IEnumerable<string> GetNeighbors(GraphModel graph, string nodeId)
    {
        return graph.Edges.Where(e => e.SourceId ==nodeId).Select(e => e.TargetId);
    }

    public static GraphModel BuildTranspose(GraphModel graph)
    {
        var transpose = new GraphModel();
        foreach(var node in graph.Nodes)
        {
            transpose.Nodes.Add(
                new Node
                {
                    Id = node.Id,
                    Label = node.Label,
                    X = node.X,
                    Y = node.Y   
                });
        }

        foreach(var edge in graph.Edges)
        {
            transpose.Edges.Add(
                new Edge
                {
                    SourceId = edge.TargetId,
                    TargetId = edge.SourceId,
                    Weight = edge.Weight
                });
        }
        return transpose;
    }
}