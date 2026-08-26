using Graph.Algorithms.Analysis;
using Graph.Algorithms.Helpers;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Analysis;

public class KosarajuAlgorithmTest
{

    private readonly KosarajuAlgorithm _algorithm = new();

    private GraphModel CreateGraph()
    {
        return new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A" },
                new Node { Id = "B" },
                new Node { Id = "C" },
                new Node { Id = "D" }
            },
            Edges =
            {
                new Edge
                {
                    SourceId = "A",
                    TargetId = "B"
                },
                new Edge
                {
                    SourceId = "B",
                    TargetId = "C"
                },
                new Edge
                {
                    SourceId = "C",
                    TargetId = "A"
                },
                new Edge
                {
                    SourceId = "C",
                    TargetId = "D"
                }
            }
        };
    }

    [Fact]
    public void Should_Find_Strongly_Connected_Components()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Equal(2, result.StronglyConnectedComponents.Count);
    }

    [Fact]
    public void Should_Find_ABC_As_Strongly_Connected_Component()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);

        Assert.Contains(
            result.StronglyConnectedComponents,
            component =>
                component.Count == 3 &&
                component.Contains("A") &&
                component.Contains("B") &&
                component.Contains("C")
        );
    }

    [Fact]
    public void Should_Find_D_As_Separate_Component()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);

        Assert.Contains(
            result.StronglyConnectedComponents,
            component =>
                component.Count == 1 &&
                component.Contains("D")
        );
    }

    [Fact]
    public void Should_Visit_All_Nodes()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Equal(4, result.VisitedNodes.Count);
    }

    [Fact]
    public void Should_Record_ExecutionSteps()
    {
        var graph = CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.NotEmpty(result.ExecutionSteps);

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "VisitedNode"
        );
    }

    [Fact]
    public void Should_Fail_When_Graph_Is_Empty()
    {
        var graph = new GraphModel();

        var result = _algorithm.Execute(graph, "A");

        Assert.False(result.Success);
        Assert.Contains("empty", result.Message);
    }


    [Fact]
    public void Transpose_Should_Reverse_All_Edges()
    {
        var graph = new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A" },
                new Node { Id = "B" }
            },
            Edges =
            {
                new Edge
                {
                    SourceId = "A",
                    TargetId = "B",
                    Weight = 1
                }
            }
        };

        var result = GraphHelper.BuildTranspose(graph);

        Assert.Single(result.Edges);

        Assert.Equal("B", result.Edges[0].SourceId);

        Assert.Equal("A", result.Edges[0].TargetId);
    }
}