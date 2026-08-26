namespace Graph.Shared;

public class ExecutionHistoryMessage
{
    public string GraphId { get; set; } = default!;
    public string Algorithm { get; set; } = "";

    public string StartNode { get; set; } = "";

    public string GoalNode { get; set; } = "";

    public int TotalCost { get; set; }

    public DateTime ExecutedAt { get; set; }
}
