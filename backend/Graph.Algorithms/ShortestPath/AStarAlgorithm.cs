using Graph.Core.Interfaces;
using Graph.Core.Models;
using Graph.Algorithms.Helpers;

namespace Graph.Algorithms.ShortestPath;
public class AStarAlgorithm: IGraphAlgorithm
{
    public string Name => "astar";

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

        if (goalNodeId == null)
        {
            return new GraphResult
            {
                Success = false,
                Message = "Goal node is required for A*."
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

        var gScore = new Dictionary<string, double>();
        var fScore = new Dictionary<string, double>();
        var previous = new Dictionary<string, string?>();
        var openSet = new PriorityQueue<string, double>();
        var closedSet = new HashSet<string>();
        var visitedEdges = new List<Edge>();
        var executionSteps = new List<ExecutionStep>();
        var stepOrder = 0;
        var path = new List<string>();

        var nodeLookup = graph.Nodes.ToDictionary(n => n.Id);
        foreach(var node in graph.Nodes)
        {
            gScore[node.Id] = double.PositiveInfinity;
            fScore[node.Id] = double.PositiveInfinity;
            previous[node.Id] = null;
        }

        gScore[startNodeId] = 0;
        var startNode = nodeLookup[startNodeId];
        var goalNode = nodeLookup[goalNodeId];

        fScore[startNodeId] = Heuristic(startNode, goalNode);

        openSet.Enqueue(startNodeId, fScore[startNodeId]);

        while(openSet.Count > 0)
        {
            var current = openSet.Dequeue();
            if (closedSet.Contains(current))
                continue;
            closedSet.Add(current);
            executionSteps.Add(new ExecutionStep
                {
                    Order = stepOrder++,
                    Action = "VisitedNode",
                    NodeId = current
                });

            if (current == goalNodeId)
            {
                
                path = PathBuilder.Build(previous, goalNodeId);
                return new GraphResult
                {
                    Success = true,
                    Message = "Shortest path found.",
                    VisitedNodes = closedSet.ToList(),
                    VisitedEdges = visitedEdges,
                    ShortestPath = path,
                    ExecutionSteps = executionSteps,
                    TotalCost = gScore[goalNodeId]
                };
            }
             

            var neighbors = graph.Edges.Where(e => e.SourceId == current);
            foreach(var edge in neighbors)
            {
                var neighbor = edge.TargetId;
                if(closedSet.Contains(neighbor))
                    continue;
                var tentativeG = gScore[current] + edge.Weight;
                if (tentativeG < gScore[neighbor])
                {
                    gScore[neighbor] = tentativeG;
                    previous[neighbor] = current;
                    visitedEdges.Add(edge);
                    executionSteps.Add(new ExecutionStep
                    {
                        Order = stepOrder++,
                        Action = "RelaxEdge",
                        SourceNodeId = edge.SourceId,
                        TargetNodeId = edge.TargetId,
                        Weight = edge.Weight
                    });
                    var heuristic = Heuristic(nodeLookup[neighbor], goalNode);
                    fScore[neighbor] = tentativeG + heuristic;
                    openSet.Enqueue(neighbor, fScore[neighbor]);
                }
            }
        }
        return new GraphResult
        {
            Success = true,
            Message = $"No path was found from '{startNodeId}' to '{goalNodeId}'.",
            VisitedNodes = closedSet.ToList(),
            VisitedEdges = visitedEdges,
            ShortestPath = path,
            ExecutionSteps = executionSteps,
            TotalCost = gScore[goalNodeId]
        }; 
    }

    private static double Heuristic(Node current, Node goal)
    {
        double dx = current.X - goal.X;
        double dy = current.Y - goal.Y;
        
        return Math.Sqrt(dx * dx + dy * dy);
    }
}