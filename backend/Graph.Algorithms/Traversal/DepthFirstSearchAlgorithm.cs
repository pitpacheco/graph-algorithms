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
        var previous = new Dictionary<string, string?>();
        foreach(var node in graph.Nodes)
        {
            previous[node.Id] = null;
        }
        var executionSteps = new List<ExecutionStep>();
        var visitedEdges = new List<Edge>();
        var stepOrder = 0;
        var result = new GraphResult
        {
            Success = true,
            Message = "Depth-First Search completed successfully.",
        };
        Visit(startNodeId, adjacency, visited, previous, result,
                executionSteps, visitedEdges, ref stepOrder, goalNodeId);
        var shortestPath = new List<string>();
        if(goalNodeId != null && visited.Contains(goalNodeId))
        {
            var current = goalNodeId;
            while(current != null)
            {
                shortestPath.Add(current);
                current = previous[current];
            }
            shortestPath.Reverse();
        }
        return new GraphResult
        {
            Success = true,
            Message = "Depth-First Search completed successfully.",
            VisitedNodes = result.VisitedNodes,
            VisitedEdges = visitedEdges,
            ShortestPath = shortestPath,
            ExecutionSteps = executionSteps,
            TotalCost = shortestPath.Count > 0
                    ? shortestPath.Count - 1
                    : 0
        };
    }

    private bool Visit(
        string nodeId,
        Dictionary<string, List<Edge>> adjacency,
        HashSet<string> visited,
        Dictionary<string, string?> previous,
        GraphResult result,
        List<ExecutionStep> executionSteps,
        List<Edge> visitedEdges,
        ref int stepOrder,
        string? goalNodeId
    )
    {
        if (visited.Contains(nodeId))
            return false;
        
        visited.Add(nodeId);
        result.VisitedNodes.Add(nodeId);

        executionSteps.Add(new ExecutionStep
        {
            Order = stepOrder++,
            Action = "VisitedNode",
            NodeId = nodeId
        });

        if (goalNodeId != null && nodeId == goalNodeId)
            return true;

        foreach(var edge in adjacency[nodeId])
        {
            if (visited.Contains(edge.TargetId))
                continue;
            previous[edge.TargetId] = nodeId;
            visitedEdges.Add(edge);

            executionSteps.Add(new ExecutionStep
            {
                Order = stepOrder++,
                Action = "RelaxEdge",
                SourceNodeId = edge.SourceId,
                TargetNodeId = edge.TargetId,
                Weight = edge.Weight
            });

            if (Visit(edge.TargetId, 
                      adjacency, 
                      visited,
                      previous,
                      result,
                      executionSteps,
                      visitedEdges,
                      ref stepOrder,
                      goalNodeId))
            {
                return true;
            }
        }   
        return false;
    }
}