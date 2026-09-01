using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Ordering;

public class TopologicalSortAlgorithm : IGraphAlgorithm
{
    public string Name => "topologicalsort";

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

        var indegree = graph.Nodes
                .ToDictionary(node => node.Id, _ => 0);
        
        foreach(Edge edge in graph.Edges)
        {
            indegree[edge.TargetId]++;
        }

        var queue = new Queue<string>(
            indegree
                .Where(x => x.Value ==0)
                .Select(x => x.Key)
        );

        var order = new List<string>();

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            order.Add(current);
            
            var outgoingEdges = graph.Edges
                    .Where(e => e.SourceId == current);

            foreach(Edge edge in outgoingEdges)
            {
                indegree[edge.TargetId]--;
                if (indegree[edge.TargetId]==0)
                    queue.Enqueue(edge.TargetId);
            }
        }

        if (order.Count != graph.Nodes.Count)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph contains a cycle."
            };
        }

        return new GraphResult
        {
            Success = true,
            Message = "Topological sort completed successfully.",
            Path = order,
            VisitedNodes = order  
        };
    }
}