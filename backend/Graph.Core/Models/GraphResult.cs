namespace Graph.Core.Models;

public class GraphResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> VisitedNodes { get; set; } = new();
    public List<Edge> VisitedEdges {get; set;} = new();
    public List<string> ShortestPath { get; set; } = new();
    public List<string> Path {get; set;} = new();
    public List<Edge> SpanningTree { get; set; } = new();
    public List<List<string>> StronglyConnectedComponents { get; set; } = new();
    public double TotalCost { get; set; }
    public List<ExecutionStep> ExecutionSteps {get; set;} = new();
}  