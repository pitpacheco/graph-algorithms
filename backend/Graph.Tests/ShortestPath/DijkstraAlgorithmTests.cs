using Graph.Algorithms.ShortestPath;
using Graph.Core.Models;

namespace Graph.Tests.ShortestPath;

public class DijkstraAlgorithmTests
{
    private readonly DijkstraAlgorithm _algorithm = new();
    private GraphModel CreateGraph()
    {
        return new GraphModel
        {
            Nodes =
            [
                new Node { Id = "A" },
                new Node { Id = "B" },
                new Node { Id = "C" },
                new Node { Id = "D" }
            ],
            Edges =
            [
                new Edge { SourceId = "A", TargetId = "B", Weight = 2 }, 
                new Edge { SourceId = "A", TargetId = "C", Weight = 5 }, 
                new Edge { SourceId = "B", TargetId = "D", Weight = 3 }, 
                new Edge { SourceId = "C", TargetId = "D", Weight = 1 }, 
            ]
        };
    }

    [Fact]
    public void Should_Find_Shortest_Path()
    {
        var graph = CreateGraph();
        var result = _algorithm.Execute(graph, "A","D");

        Assert.True(result.Success);
        Assert.Equal(["A", "B", "D"], result.ShortestPath );
        Assert.Equal(5, result.TotalCost);
    }

    [Fact]
    public void Should_Fail_When_Start_Node_Does_Not_Exist()
    {
        var graph = CreateGraph();
        var result = _algorithm.Execute(graph, "X","D");

        Assert.False(result.Success);
        Assert.Contains("Start node",result.Message);
    }

    [Fact]
    public void Should_Fail_When_Goal_Node_Does_Not_Exist()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A", "X");
        Assert.False(result.Success);
        Assert.Contains("Goal node", result.Message);
    }

    [Fact]
    public void Should_Fail_When_Graph_Contains_Negative_Weight()
    {
        var graph = CreateGraph();

        graph.Edges[0].Weight = -2;

        var result = _algorithm.Execute(graph, "A", "D");
        
        Assert.False(result.Success);
        Assert.Contains("negative", result.Message);
    }
    
    [Fact]
    public void Should_Fail_When_Goal_Is_Unreachable()
    {
        var graph = CreateGraph();

        graph.Edges.RemoveAll(e => e.TargetId == "D");

        var result = _algorithm.Execute(graph, "A", "D");

        Assert.False(result.Success);
        Assert.Contains("No path", result.Message);
    }
}