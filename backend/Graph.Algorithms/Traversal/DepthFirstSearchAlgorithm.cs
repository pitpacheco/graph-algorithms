using Graph.Core.Models;
using Graph.Core.Interfaces;
using Graph.Algorithms.Builders;


namespace Graph.Algorithms.Traversal;
public class DepthFirstSearchAlgorithm : IGraphAlgorithm
{
    public string Name => "dfs";
    public GraphResult Execute(
        GraphModel graph,
        string startNodeId,
        string? goalNodeId = null)
    {
        var adjacency = AdjacencyListBuilder.Build(graph);
        var visited = new HashSet<string>();
        var result = new GraphResult
        {
            Success = true,
            Message = "Depth-First Search completed successfully.",
        };
        Visit(startNodeId, adjacency, visited, result);
        return result;
    }

    private void Visit(
        string nodeId,
        Dictionary<string, List<Edge>> adjacency,
        HashSet<string> visited,
        GraphResult result
    )
    {
        if (visited.Contains(nodeId))
        {
            return;
        }
        visited.Add(nodeId);
        result.VisitedNodes.Add(nodeId);
        foreach(var edge in adjacency[nodeId])
        {
            Visit(edge.TargetId, adjacency, visited, result);
        }   
        
    }
}