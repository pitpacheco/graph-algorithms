namespace Graph.Core.Models;

public class GraphResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> VisitedNodes { get; set; } = new();
    public List<Edge> Path { get; set; } = new();
    public double TotalCost { get; set; }
}  