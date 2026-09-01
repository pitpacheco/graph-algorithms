using Graph.Algorithms.Ordering;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Ordering;

public class TopologicalSortAlgorithmTests
{
    private readonly TopologicalSortAlgorithm _algorithm = new();

    private GraphModel CreateGraph()
    {
        return new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A" },
                new Node { Id = "B" },
                new Node { Id = "C" },
                new Node { Id = "D" },
                new Node { Id = "E" },
                new Node { Id = "F" }
            },
            Edges =
            {
                new Edge { SourceId = "A", TargetId = "B" },
                new Edge { SourceId = "A", TargetId = "C" },
                new Edge { SourceId = "B", TargetId = "D" },
                new Edge { SourceId = "C", TargetId = "D" },
                new Edge { SourceId = "D", TargetId = "E" },
                new Edge { SourceId = "E", TargetId = "F" }
            }
        };
    }

    [Fact]
    public void Should_Return_Valid_Topological_Order()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Equal(6, result.Path.Count);
    }

    [Fact]
    public void Should_Place_A_Before_Its_Dependencies()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);

        var path = result.Path;

        Assert.True(
            path.IndexOf("A") < path.IndexOf("B")
        );

        Assert.True(
            path.IndexOf("A") < path.IndexOf("C")
        );

        Assert.True(
            path.IndexOf("B") < path.IndexOf("D")
        );

        Assert.True(
            path.IndexOf("C") < path.IndexOf("D")
        );

        Assert.True(
            path.IndexOf("D") < path.IndexOf("E")
        );

        Assert.True(
            path.IndexOf("E") < path.IndexOf("F")
        );
    }

    [Fact]
    public void Should_Detect_Cycle()
    {
        var graph = CreateGraph();

        graph.Edges.Add(
            new Edge
            {
                SourceId = "F",
                TargetId = "A"
            });

        var result = _algorithm.Execute(graph, "A");

        Assert.False(result.Success);
        Assert.Contains("cycle", result.Message,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Should_Fail_When_Graph_Is_Empty()
    {
        var graph = new GraphModel();

        var result = _algorithm.Execute(graph, "A");

        Assert.False(result.Success);
        Assert.Contains("empty", result.Message,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Should_Visit_All_Nodes()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Equal(6, result.VisitedNodes.Count);
    }
}