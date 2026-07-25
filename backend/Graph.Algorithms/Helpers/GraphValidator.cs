
using Graph.Core.Models;

public class GraphValidator
{
    public GraphResult? ValidateGraph(
        GraphModel graph,
        string startNodeId,
        string? goalNodeId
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
        return null;
    }
}