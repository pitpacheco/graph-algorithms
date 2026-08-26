using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.ShortestPath;

public class BellmanFordAlgorithm: IGraphAlgorithm
{
    public string Name => "bellmanford";

    public GraphResult Execute(
        GraphModel graph,
        string startNodeId, 
        string? goalNodeId = null
    )
    {
        if(!graph.Nodes.Any(n => n.Id == startNodeId))
        {
            return new GraphResult
            {
              Success = false,
              Message = $"Start node '{startNodeId}' was not found."  
            };
        }

        if (goalNodeId != null && 
            !graph.Nodes.Any(n => n.Id == goalNodeId))
        {
            return new GraphResult
            {
              Success = false,
              Message = $"Goal node '{goalNodeId}' was not found."
            };
        }

        
        // Mejor distancia conocida
        var distances = new Dictionary<string, double>();
        // Camino recorrido
        var previous = new Dictionary<string, string?>();

        var visitedEdges = new List<Edge>();
        var executionSteps = new List<ExecutionStep>();
        var stepOrder =0;
        
        foreach(var node in graph.Nodes)
        {
            distances[node.Id] = double.PositiveInfinity;
            previous[node.Id] = null;
        }
        distances[startNodeId] = 0;
        
        for (int i =0; i < graph.Nodes.Count - 1; i++)
        {
            foreach (var edge in graph.Edges)
            {
                if (distances[edge.SourceId] == double.PositiveInfinity)
                    continue;

                executionSteps.Add(new ExecutionStep
                {
                    Order = stepOrder++,
                    Action = "VisitedNode", 
                    NodeId = edge.SourceId
                });

                var newDistance = distances[edge.SourceId] + edge.Weight;
                if (newDistance < distances[edge.TargetId])
                {
                    distances[edge.TargetId] = newDistance;
                    previous[edge.TargetId] = edge.SourceId;

                    visitedEdges.Add(edge);
                    executionSteps.Add(new ExecutionStep
                    {
                        Order = stepOrder++,
                        Action = "RelaxEdge",
                        SourceNodeId = edge.SourceId,
                        TargetNodeId = edge.TargetId,
                        Weight = edge.Weight
                    });
                }
            }
        }

        foreach (var edge in graph.Edges)
        {
            if (distances[edge.SourceId] == double.PositiveInfinity)
                continue;
            
            executionSteps.Add(new ExecutionStep
            {
                Order = stepOrder++,
                Action = "VisitedNode", 
                NodeId = edge.SourceId
            });

            var newDistance = distances[edge.SourceId] + edge.Weight;

            if (newDistance < distances[edge.TargetId])
            {
                return new GraphResult
                        {
                            Success = false,
                            Message = "The graph contains a negative weight cycle."
                        };
            }
        }

        if (goalNodeId != null &&
            distances[goalNodeId] == double.PositiveInfinity)
        {
            return new GraphResult
            {
                Success = false,
                Message = $"No path exists from {startNodeId} to {goalNodeId}."
            };
        }

        var path = new List<string>();
        var current = goalNodeId;
        if (goalNodeId != null)
        {
            while(current != null)
            {
                path.Add(current);
                current = previous[current];
            }
        }

        path.Reverse();

        return new GraphResult
        {
            Success = true,
            Message = "Shortest path found.",
            VisitedNodes = graph.Nodes
                    .Where(n => distances[n.Id] != double.PositiveInfinity)
                    .Select(n => n.Id)
                    .ToList(),
            VisitedEdges = visitedEdges,
            ShortestPath = path,
            ExecutionSteps = executionSteps,
            TotalCost = goalNodeId == null 
                ? 0 
                : distances[goalNodeId]
        };
    }
}