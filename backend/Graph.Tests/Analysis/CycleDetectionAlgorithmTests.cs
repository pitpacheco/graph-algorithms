using Graph.Algorithms.Analysis;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Analysis;

public class CycleDetectionAlgorithmTests
{
    private readonly CycleDetectionAlgorithm _algorithm = new();

    private GraphModel CreateAcyclicGraph()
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
                new Edge { SourceId = "A", TargetId = "B", Weight = 1 },
                new Edge { SourceId = "B", TargetId = "C", Weight = 2 },
                new Edge { SourceId = "C", TargetId = "D", Weight = 3 }
            }
        };
    }

    private GraphModel CreateCyclicGraph()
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
                new Edge { SourceId = "A", TargetId = "B", Weight = 1 },
                new Edge { SourceId = "B", TargetId = "C", Weight = 2 },
                new Edge { SourceId = "C", TargetId = "A", Weight = 3 },
                new Edge { SourceId = "C", TargetId = "D", Weight = 4 }
            }
        };
    }

    [Fact]
    public void Should_Detect_Cycle()
    {
        var graph = CreateCyclicGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Contains("Cycle detected", result.Message);
    }

    [Fact]
    public void Should_Not_Detect_Cycle()
    {
        var graph = CreateAcyclicGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Contains("No cycles detected", result.Message);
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
    public void Should_Visit_All_Reachable_Nodes()
    {
        var graph = CreateAcyclicGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.Equal(
            ["A", "B", "C", "D"],
            result.VisitedNodes
        );
    }

    [Fact]
    public void Should_Record_Visited_Edges()
    {
        var graph = CreateAcyclicGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.Equal(3, result.VisitedEdges.Count);
    }

    [Fact]
    public void Should_Record_ExecutionSteps()
    {
        var graph = CreateCyclicGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.NotEmpty(result.ExecutionSteps);

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "VisitedNode"
        );

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "CycleDetected"
        );
    }

    [Fact]
    public void Should_Record_Cycle_Edge()
    {
        var graph = CreateCyclicGraph();

        var result = _algorithm.Execute(graph, "A");

        var cycleStep = result.ExecutionSteps
            .First(step => step.Action == "CycleDetected");

        Assert.Equal("C", cycleStep.SourceNodeId);
        Assert.Equal("A", cycleStep.TargetNodeId);
    }
}