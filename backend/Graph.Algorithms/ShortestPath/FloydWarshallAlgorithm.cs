using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.ShortestPath;

public class FloydWarshallAlgorithm : IGraphAlgorithm
{
    public string Name => "floydwarshall";

    public GraphResult Execute(
        GraphModel graph,
        string startNodeId,
        string? goalNodeId = null)
    {
        if (!graph.Nodes.Any(n => n.Id == startNodeId))
        {
            return new GraphResult
            {
                Success = false,
                Message = $"Start node '{startNodeId}' was not found."
            };
        }

        if (goalNodeId == null)
        {
            return new GraphResult
            {
                Success = false,
                Message = "Goal node is required."
            };
        }

        if (!graph.Nodes.Any(n => n.Id == goalNodeId))
        {
            return new GraphResult
            {
                Success = false,
                Message = $"Goal node '{goalNodeId}' was not found."
            };
        }

        var nodes = graph.Nodes.ToList();

        var index = nodes
            .Select((node, i) => new { node.Id, Index = i })
            .ToDictionary(x => x.Id, x => x.Index);

        int n = nodes.Count;

        var distance = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                distance[i, j] =
                    i == j
                        ? 0
                        : double.PositiveInfinity;
            }
        }

        var next = new string?[n, n];

        foreach (var edge in graph.Edges)
        {
            var from = index[edge.SourceId];
            var to = index[edge.TargetId];

            if (edge.Weight < distance[from, to])
            {
                distance[from, to] = edge.Weight;
                next[from, to] = edge.TargetId;
            }
        }

        var executionSteps = new List<ExecutionStep>();
        var visitedNodes = new List<string>();
        var visitedEdges = new List<Edge>();

        int stepOrder = 0;

        // Registrar nodos procesados por Floyd-Warshall
        for (int k = 0; k < n; k++)
        {
            var intermediateNode = nodes[k];

            if (!visitedNodes.Contains(intermediateNode.Id))
            {
                visitedNodes.Add(intermediateNode.Id);

                executionSteps.Add(new ExecutionStep
                {
                    Order = stepOrder++,
                    Action = "VisitedNode",
                    NodeId = intermediateNode.Id
                });
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (distance[i, k] == double.PositiveInfinity ||
                        distance[k, j] == double.PositiveInfinity)
                    {
                        continue;
                    }

                    var newDistance =
                        distance[i, k] + distance[k, j];

                    if (newDistance < distance[i, j])
                    {
                        distance[i, j] = newDistance;

                        next[i, j] = next[i, k];

                        var sourceId = nodes[i].Id;
                        var targetId = nodes[j].Id;

                        visitedEdges.Add(
                            new Edge
                            {
                                SourceId = sourceId,
                                TargetId = targetId,
                                Weight = newDistance
                            });

                        executionSteps.Add(new ExecutionStep
                        {
                            Order = stepOrder++,
                            Action = "RelaxEdge",
                            SourceNodeId = sourceId,
                            TargetNodeId = targetId,
                            Weight = newDistance
                        });
                    }
                }
            }
        }

        var start = index[startNodeId];
        var goal = index[goalNodeId];

        // Caso A -> A
        if (start == goal)
        {
            return new GraphResult
            {
                Success = true,
                Message = "Start and goal nodes are the same.",
                VisitedNodes = visitedNodes,
                VisitedEdges = visitedEdges,
                ShortestPath = [startNodeId],
                ExecutionSteps = executionSteps,
                TotalCost = 0
            };
        }

        if (next[start, goal] == null)
        {
            return new GraphResult
            {
                Success = false,
                Message = "No path exists between the specified nodes.",
                VisitedNodes = visitedNodes,
                VisitedEdges = visitedEdges,
                ExecutionSteps = executionSteps
            };
        }

        var path = new List<string>();

        var current = startNodeId;

        path.Add(current);

        while (current != goalNodeId)
        {
            current = next[index[current], goal]!;

            path.Add(current);
        }

        return new GraphResult
        {
            Success = true,
            Message = "Shortest path found.",
            VisitedNodes = visitedNodes,
            VisitedEdges = visitedEdges,
            ShortestPath = path,
            ExecutionSteps = executionSteps,
            TotalCost = distance[start, goal]
        };
    }
}