using System.ComponentModel;
using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Ordering;

public class TopologicalSortAlgorithm : IGraphAlgorithm
{
    public string Name => "topologicalsort";

    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
    {
        var inDegree = new Dictionary<string, int>();

        foreach(Node node in graph.Nodes)
        {
            inDegree[node.Id] = 0;
        }

        foreach(Edge edge in graph.Edges)
        {
            inDegree[edge.TargetId]++;
        }

        var queue = new Queue<string>();

        foreach(var item in inDegree)
        {
            if(item.Value == 0)
            {
                queue.Enqueue(item.Key);
            }
        }
        var result = new GraphResult();

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            result.Path.Add(current);

            var neighbors = graph.Edges.Where(e => e.SourceId == current);
            foreach(Edge edge in neighbors)
            {
                inDegree[edge.TargetId]--;
                if (inDegree[edge.TargetId]==0)
                    queue.Enqueue(edge.TargetId);
            }
        }

        if (result.Path.Count != graph.Nodes.Count)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph contains a cycle."
            };
        }

        result.Success = true;
        result.Message = "Topological sort completed successfully.";
        return result;
    }
}