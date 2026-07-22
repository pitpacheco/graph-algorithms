namespace Graph.Core.Models;

public class Edge {
    public string SourceId { get; set; } = string.Empty;
    public string TargetId { get; set; } = string.Empty;
    public double Weight { get; set; }
}