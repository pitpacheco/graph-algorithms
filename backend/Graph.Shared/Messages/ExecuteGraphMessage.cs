namespace Graph.Shared.Messages;

public class ExecuteGraphMessage
{
    public string GraphId { get; set; } = string.Empty;
    public string Algorithm { get; set; } = string.Empty;
    public string? StartNodeId { get; set; }
    public string? GoalNodeId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}