using System.IO.Pipelines;
using Graph.Algorithms.ShortestPath;
using Graph.Core.Models;

namespace Graph.Tests.ShortestPath;

public class BellmanFordAlgorithmTests
{
    private readonly BellmanFordAlgorithm _algorithm = new();

    [Fact]
    public void Should_Find_Shortest_Path()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.Equal(["A", "C", "F"],result.ShortestPath);
        Assert.Equal(7, result.TotalCost);
    }

    [Fact]
    public void Should_Handle_Negative_Weight()
    {
        var graph = GraphModelRecreation.CreateGraph();

        graph.Edges.Add(new Edge
        {
            SourceId = "C",
            TargetId = "D",
            Weight = -6
        });

        var result = _algorithm.Execute(graph, "A", "D");

        Assert.True(result.Success);
        Assert.Equal(-1, result.TotalCost);
    }
    
    [Fact] 
    public void Should_Fail_When_Start_Node_Does_Not_Exist() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        var result = _algorithm.Execute(graph, "X", "F"); 
        
        Assert.False(result.Success); 
        Assert.Contains("Start node", result.Message); 
    } 
    
    [Fact] 
    public void Should_Fail_When_Goal_Node_Does_Not_Exist() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        var result = _algorithm.Execute(graph, "A", "X"); 
        Assert.False(result.Success); 
        Assert.Contains("Goal node", result.Message); 
    } 
    
    [Fact] 
    public void Should_Fail_When_Goal_Is_Unreachable() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        graph.Edges.RemoveAll(e => e.TargetId == "D"); 
        var result = _algorithm.Execute(graph, "A", "D"); 
        Assert.False(result.Success); 
        Assert.Contains("No path", result.Message); 
    } 
    
    [Fact] 
    public void Should_Detect_Negative_Weight_Cycle() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        graph.Edges.Add(new Edge { SourceId = "D", TargetId = "C", Weight = -10 }); 
        graph.Edges.Add(new Edge { SourceId = "C", TargetId = "D", Weight = 1 }); 
        var result = _algorithm.Execute(graph, "A", "D"); 
        Assert.False(result.Success); 
        Assert.Contains("negative weight cycle", result.Message); 
    } 
    
    [Fact] 
    public void Should_Record_VisitedNodes() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        var result = _algorithm.Execute(graph, "A", "D"); 
        Assert.True(result.Success); 
        Assert.NotEmpty(result.VisitedNodes); 
    } 
    
    [Fact] 
    public void Should_Record_VisitedEdges() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        var result = _algorithm.Execute(graph, "A", "D"); 
        Assert.True(result.Success); 
        Assert.NotEmpty(result.VisitedEdges); 
    } 
    
    [Fact] 
    public void Should_Record_ExecutionSteps() 
    { 
        var graph = GraphModelRecreation.CreateGraph(); 
        var result = _algorithm.Execute(graph, "A", "D"); 
        Assert.True(result.Success); 
        Assert.NotEmpty(result.ExecutionSteps); 
        Assert.Contains( 
            result.ExecutionSteps, 
            step => step.Action == "RelaxEdge" 
        ); 
    }
}