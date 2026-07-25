using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Analysis;

public class CycleDetectionAlgorithm : IGraphAlgorithm
{
    public string Name => "cycle";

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

        return new GraphResult();
    }
}