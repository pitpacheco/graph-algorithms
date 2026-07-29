using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.ShortestPath;

public class FloydWarshallAlgorithm : IGraphAlgorithm
{
    public string Name => "floydwarshall";

    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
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
                    .Select((node, i) => new { node.Id, Index = i})
                    .ToDictionary(x => x.Id, x => x.Index);

        int n = nodes.Count;
        var distance = new double[n,n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i == j)
                    distance[i, j] = 0;
                else 
                    distance[i, j] = double.PositiveInfinity;
            }
        }
       
        var next = new string?[n, n];
        foreach(Edge edge in graph.Edges)
        {
            var from = index[edge.SourceId];
            var to = index[edge.TargetId];
            distance[from, to] = edge.Weight;
            next[from, to] = edge.TargetId;
        }

        for(int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j =0; j < n; j++)
                {
                    if(distance[i, k] == double.PositiveInfinity ||
                        distance[k, j] == double.PositiveInfinity)
                    {
                        continue;
                    }
                    var newDistance = distance[i, k] + distance[k,j];
                    if (newDistance < distance[i,j])
                    {
                        distance[i, j] = newDistance;
                        next[i,j] = next[i,k];
                    }
                }
            }
        }

        var start = index[startNodeId];
        var goal = index[goalNodeId];

        if (next[start, goal] == null)
        {
            return new GraphResult
            {
                Success = false,
                Message = "No path exists between the specified nodes."
            };
        }

        var path = new List<string>();

        var current = startNodeId;
        path.Add(current);

        while(current != goalNodeId)
        {
            current = next[index[current], goal]!;
            path.Add(current);
        }

        return new GraphResult
        {
            Success = true,
            Message = "Shortest path found.",
            ShortestPath = path,
            TotalCost = distance[start, goal]
        };
        

    }
}