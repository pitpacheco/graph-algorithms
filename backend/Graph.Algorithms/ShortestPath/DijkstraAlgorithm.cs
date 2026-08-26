using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.ShortestPath;

public class DijkstraAlgorithm : IGraphAlgorithm
{
    public string Name => "dijkstra";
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
        if (goalNodeId != null && 
            !graph.Nodes.Any(n => n.Id == goalNodeId))
        {
            return new GraphResult
            {
              Success = false,
              Message = $"Goal node '{goalNodeId}' was not found."
            };
        }

        if(graph.Edges.Any(e => e.Weight < 0))
        {
            return new GraphResult
            {
                Success = false,
                Message = "Dijkstra does not support negative edge weights."
            };
        }

        // Mejor distancia conocida
        var distances = new Dictionary<string, double>();
        // Camino recorrido
        var previous = new Dictionary<string, string?>();
        // Proximo nodo a explorar
        var queue = new PriorityQueue<string, double>();
        // Evitar procesar dos veces un nodo 
        var visited = new HashSet<string>();

        foreach(var node in graph.Nodes)
        {
            distances[node.Id] = double.PositiveInfinity;
            previous[node.Id] = null;
        }
        distances[startNodeId] = 0;
        queue.Enqueue(startNodeId, 0);
        var visitedEdges = new List<Edge>();
        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (visited.Contains(current))
            {
                continue;
            }
            visited.Add(current);
            executionSteps.Add(new ExecutionStep
            {
               Order = stepOrder++,
               Action = "VisitedNode",
               NodeId = current 
            });

            if (current == goalNodeId)
            {
                break;
            }
            var neighbors = graph.Edges.Where(e => e.SourceId == current);
            foreach(Edge edge in neighbors)
            {
                var newDistance = distances[current] + edge.Weight;
                if (newDistance < distances[edge.TargetId])
                {
                    distances[edge.TargetId] = newDistance;
                    previous[edge.TargetId] = current;
                    
                    executionSteps.Add(new ExecutionStep
                    {
                        Order = stepOrder++,
                        Action = "RelaxEdge",
                        SourceNodeId = edge.SourceId,
                        TargetNodeId = edge.TargetId,
                        Weight = edge.Weight
                    });

                    queue.Enqueue(edge.TargetId, newDistance);
                }
            }
        }
        
        if (goalNodeId != null && 
            distances[goalNodeId] == double.PositiveInfinity)
        {
            return new GraphResult
            {
                Success = false,
                Message = $"No path found from {startNodeId} to {goalNodeId}."
            };
        }

        var shortestPath = new List<string>();
        if (goalNodeId != null)
        {
            shortestPath = BuildShortestPath(previous, goalNodeId);
        }
        
        return new GraphResult
        {
            Success = true,
            Message = "Shortest path found.",
            VisitedNodes = visited.ToList(),
            VisitedEdges = visitedEdges,
            ShortestPath = shortestPath,
            TotalCost = goalNodeId == null
                ? 0
                : distances[goalNodeId],
            ExecutionSteps = executionSteps
        };
    }

    private List<string> BuildShortestPath(Dictionary<string, string?> previous, string goalNodeId)
    {
        var path = new List<string>();
        var currentNode = goalNodeId;
        while (currentNode != null)
        {
            path.Add(currentNode);
            currentNode = previous[currentNode];
        }
        path.Reverse();
        return path;
    }
}