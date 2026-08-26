using Graph.Algorithms.Traversal;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Traversal;
public class BreadthFirstSearchAlgorithmTests
{
    private readonly BreadthFirstSearchAlgorithm _algorithm = new();
        // Arrange
        private GraphModel CreateGraph()
        {
            return new GraphModel
            {
                Nodes =
                {
                    new Node { Id = "A", Label = "A" },
                    new Node { Id = "B", Label = "B" },
                    new Node { Id = "C", Label = "C" },
                    new Node { Id = "D", Label = "D" },
                    new Node { Id = "E", Label = "E" },
                    new Node { Id = "F", Label = "F" }
                },
                Edges =
                [
                    new Edge { SourceId = "A", TargetId = "B", Weight = 2 },
                    new Edge { SourceId = "A", TargetId = "C", Weight = 5 },
                    new Edge { SourceId = "B", TargetId = "D", Weight = 3 },
                    new Edge { SourceId = "B", TargetId = "E", Weight = 1 },
                    new Edge { SourceId = "C", TargetId = "F", Weight = 2 }
                ]
            };
        }
    [Fact]
    public void BFS_Should_Visit_All_Nodes()
    {
        var graph = CreateGraph();
        // Act
        var result = _algorithm.Execute(graph, "A", "F");

        // Assert
        Assert.Equal(6, result.VisitedNodes.Count);
        Assert.Equal(
            new[]
            {
                "A", "B", "C", "D", "E", "F"
            },
            result.VisitedNodes
        );
    }

    [Fact]
    public void Should_Find_Shortest_Path()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.Equal(["A", "C", "F"], result.ShortestPath);
        Assert.Equal(2, result.TotalCost);
    }

    [Fact]
    public void Should_Fail_When_Start_Node_Does_Not_Exist()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "X", "F");

        Assert.False(result.Success);
        Assert.Contains("Start node", result.Message);     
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
    public void Should_Fail_When_Goal_Is_Unreachable()
    {
        var graph = CreateGraph();

        graph.Edges.RemoveAll(e => e.TargetId == "F");

        var result = _algorithm.Execute(graph, "A", "F");

        Assert.False(result.Success);
        Assert.Contains("No path", result.Message);
    }


    
    [Fact]
    public void Should_Find_Path_With_Fewest_Edges()
    {
        var graph = CreateGraph();
        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.Equal(["A","C", "F"], result.ShortestPath);
        Assert.Equal(2, result.TotalCost);

    }

    
    [Fact]
    public void Should_Record_ExecutionSteps()
    {
        var graph = CreateGraph();
        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.NotEmpty(result.ExecutionSteps);
        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "VisitedNode"
        );
    }


}