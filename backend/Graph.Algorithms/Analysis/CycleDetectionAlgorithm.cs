using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Analysis;

public class CycleDetectionAlgorithm : IGraphAlgorithm
{
    public string Name => "cycle";

    public GraphResult Execute(
        GraphModel graph,
        string startNodeId,
        string? goalNodeId = null)
    {
        if (graph.Nodes.Count == 0)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph is empty."
            };
        }

        if(!graph.Nodes.Any(n => n.Id == startNodeId))
        {
            return new GraphResult
            {
                Success = false,
                Message = $"Start node '{startNodeId}' was not found."
            };
        }

        var visited = new HashSet<string>();
        var recursionStack = new HashSet<string>();

        var visitedNodes = new List<string>();
        var visitedEdges = new List<Edge>();
        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;

        foreach (var node in graph.Nodes)
        {
            if (visited.Contains(node.Id))
                continue;

            if (HasCycle(
                graph,
                node.Id,
                visited,
                recursionStack,
                visitedNodes,
                visitedEdges,
                executionSteps,
                ref stepOrder))
            {
                return new GraphResult
                {
                    Success = true,
                    Message = "Cycle detected.",
                    VisitedNodes = visitedNodes,
                    VisitedEdges = visitedEdges,
                    ExecutionSteps = executionSteps
                };
            }
        }

        return new GraphResult
        {
            Success = true,
            Message = "No cycles detected.",
            VisitedNodes = visitedNodes,
            VisitedEdges = visitedEdges,
            ExecutionSteps = executionSteps
        };
    }

    private bool HasCycle(
        GraphModel graph,
        string current,
        HashSet<string> visited,
        HashSet<string> recursionStack,
        List<string> visitedNodes,
        List<Edge> visitedEdges,
        List<ExecutionStep> executionSteps,
        ref int stepOrder)
    {
        visited.Add(current);
        recursionStack.Add(current);

        visitedNodes.Add(current);

        executionSteps.Add(new ExecutionStep
        {
            Order = stepOrder++,
            Action = "VisitedNode",
            NodeId = current
        });

        var neighbors = graph.Edges
            .Where(e => e.SourceId == current);

        foreach (var edge in neighbors)
        {
            var neighbor = edge.TargetId;

            if (!visited.Contains(neighbor))
            {
                visitedEdges.Add(edge);

                executionSteps.Add(new ExecutionStep
                {
                    Order = stepOrder++,
                    Action = "RelaxEdge",
                    SourceNodeId = edge.SourceId,
                    TargetNodeId = edge.TargetId,
                    Weight = edge.Weight
                });

                if (HasCycle(
                    graph,
                    neighbor,
                    visited,
                    recursionStack,
                    visitedNodes,
                    visitedEdges,
                    executionSteps,
                    ref stepOrder))
                {
                    return true;
                }
            }
            else if (recursionStack.Contains(neighbor))
            {
                executionSteps.Add(new ExecutionStep
                {
                    Order = stepOrder++,
                    Action = "CycleDetected",
                    SourceNodeId = edge.SourceId,
                    TargetNodeId = edge.TargetId,
                    Weight = edge.Weight
                });

                return true;
            }
        }

        recursionStack.Remove(current);

        return false;
    }
}