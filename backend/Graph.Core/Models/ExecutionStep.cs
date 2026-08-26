namespace Graph.Core.Models;
public class ExecutionStep
{
    public int Order { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? NodeId { get; set; }
    public string? SourceNodeId { get; set; }
    public string? TargetNodeId { get; set; }
    public double? Weight { get; set; }
}