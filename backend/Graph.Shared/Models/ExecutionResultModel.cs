using Graph.Core.Models;
using Graph.Shared.Enums;

namespace Graph.Shared.Models;

public class ExecutionResultModel
{
    public string GraphId {get; set; } = string.Empty;
    public string Algorithm { get; set; } = string.Empty;
    public string? StartNodeId { get; set; }
    public string? GoalNodeId { get; set; }
    public DateTime ExecutedAt { get; set; }
    public GraphResult Result { get; set; } = new();
    public string ExecutionId { get; set; } = Guid.NewGuid().ToString("N");
    public ExecutionStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
}