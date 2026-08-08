namespace Graph.Shared.Requests;

public class ExecuteGraphRequest
{
    public string GraphId {get; set;} = string.Empty;
    public string Algorithm { get; set; } = string.Empty;
    public string? StartNodeId { get; set; }
    public string? EndNodeId { get; set; }
}