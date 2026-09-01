using Graph.Algorithms.ShortestPath;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.ShortestPath;

public class FloydWarshallAlgorithmTests
{
    private readonly FloydWarshallAlgorithm _algorithm = new();

    private GraphModel CreateGraph()
    {
        return new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A", Label = "A" },
                new Node { Id = "B", Label = "B" },
                new Node { Id = "C", Label = "C" },
                new Node { Id = "D", Label = "D" }
            },
            Edges =
            {
                new Edge { SourceId = "A", TargetId = "B", Weight = 2 },
                new Edge { SourceId = "A", TargetId = "C", Weight = 5 },
                new Edge { SourceId = "B", TargetId = "C", Weight = 1 },
                new Edge { SourceId = "B", TargetId = "D", Weight = 4 },
                new Edge { SourceId = "C", TargetId = "D", Weight = 2 }
            }
        };
    }

    [Fact]
    public void Should_Find_Shortest_Path()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "A", "D");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(
            ["A", "B", "C", "D"],
            result.ShortestPath
        );

        Assert.Equal(5, result.TotalCost);
    }

    [Fact]
    public void Should_Find_Direct_Path_When_It_Is_Shortest()
    {
        // Arrange
        var graph = CreateGraph();

        graph.Edges.Add(
            new Edge
            {
                SourceId = "A",
                TargetId = "D",
                Weight = 3
            });

        // Act
        var result = _algorithm.Execute(graph, "A", "D");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(["A", "D"], result.ShortestPath);
        Assert.Equal(3, result.TotalCost);
    }

    [Fact]
    public void Should_Fail_When_Start_Node_Does_Not_Exist()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "X", "D");

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Start node", result.Message);
    }

    [Fact]
    public void Should_Fail_When_Goal_Node_Is_Null()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "A");

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Goal node is required", result.Message);
    }

    [Fact]
    public void Should_Fail_When_Goal_Node_Does_Not_Exist()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "A", "X");

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Goal node", result.Message);
    }

    [Fact]
    public void Should_Fail_When_Goal_Is_Unreachable()
    {
        // Arrange
        var graph = CreateGraph();

        graph.Edges.RemoveAll(e => e.TargetId == "D");

        // Act
        var result = _algorithm.Execute(graph, "A", "D");

        // Assert
        Assert.False(result.Success);
        Assert.Contains("No path", result.Message);
    }

    [Fact]
    public void Should_Use_Intermediate_Nodes_To_Find_Shorter_Path()
    {
        // Arrange
        var graph = CreateGraph();

        // A -> D directo = 10
        graph.Edges.Add(
            new Edge
            {
                SourceId = "A",
                TargetId = "D",
                Weight = 10
            });

        // A -> B -> C -> D = 2 + 1 + 2 = 5

        // Act
        var result = _algorithm.Execute(graph, "A", "D");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(["A", "B", "C", "D"], result.ShortestPath);
        Assert.Equal(5, result.TotalCost);
    }

    [Fact]
    public void Should_Find_Shortest_Path_Between_Two_Nodes()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "B", "D");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(["B", "C", "D"], result.ShortestPath);
        Assert.Equal(3, result.TotalCost);
    }

    [Fact]
    public void Should_Return_Single_Node_When_Start_Equals_Goal()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "A", "A");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(["A"], result.ShortestPath);
        Assert.Equal(0, result.TotalCost);
    }

    [Fact]
    public void Should_Record_ExecutionSteps()
    {
        // Arrange
        var graph = CreateGraph();

        // Act
        var result = _algorithm.Execute(graph, "A", "D");

        // Assert
        Assert.True(result.Success);

        Assert.NotEmpty(result.ExecutionSteps);

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "VisitedNode"
        );

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "RelaxEdge"
        );
    }
}