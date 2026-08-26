using Graph.Algorithms.Helpers;
using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Analysis;

public class KosarajuAlgorithm : IGraphAlgorithm
{
    public string Name => "kosaraju";

    // startNodeId is ignored because the algorithm
    // must explore every connected component.
    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
    {
        
        if (graph.Nodes.Count == 0)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph is empty."
            };
        }
        var visited = new HashSet<string>();
        var stack = new Stack<string>();

        foreach(var node in graph.Nodes)
        {
            if (!visited.Contains(node.Id))
            {
                FillOrder(graph, node.Id, visited, stack);
            }
        }
        var transpose = GraphHelper.BuildTranspose(graph);
        visited.Clear();

        var components = new List<List<string>>();
        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if(!visited.Contains(current))
            {
                var component = new List<string>();
                DFSCollect(
                    transpose,
                    current,
                    visited,
                    component
                );

                components.Add(component);
                foreach (var nodeId in component)
                {
                    executionSteps.Add(new ExecutionStep
                    {
                        Order = stepOrder++,
                        Action = "VisitedNode",
                        NodeId = nodeId
                    });
                }
            }
           
        }
        return new GraphResult
        {
            Success = true,
            Message = $"{components.Count} strongly connected components found.",
            StronglyConnectedComponents = components,
            VisitedNodes = graph.Nodes
                                .Select(n => n.Id)
                                .ToList(),
            ExecutionSteps = executionSteps
        };
    }

    private void DFSCollect(GraphModel graph, string current, HashSet<string> visited, List<string> component)
    {
        visited.Add(current);
        component.Add(current);
        var neighbors = GraphHelper.GetNeighbors(graph, current);

        foreach(var neighbor in neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                DFSCollect(graph, neighbor, visited, component);
            }
        }
    }

    private void FillOrder(
        GraphModel graph,
        string current,
        HashSet<string> visited,
        Stack<string> stack
    )
    {
        visited.Add(current);
        var neighbors = GraphHelper.GetNeighbors(graph, current);

        foreach(var neighbor in neighbors)
        {
            if(!visited.Contains(neighbor))
            {
                FillOrder(graph, neighbor, visited, stack);
            }
        }

        stack.Push(current);

    }
}