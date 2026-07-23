using Graph.Core.Models;

namespace Graph.Shared;

public class GraphExecutionRequest
{
    public string Algorithm { get; set; } = string.Empty;
    public string StartNodeId { get; set; } = string.Empty;
    public string? GoalNodeId { get; set; }
    public GraphModel Graph { get; set; } = new GraphModel();
}