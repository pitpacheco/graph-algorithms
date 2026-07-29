using Graph.Algorithms.Analysis;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Analysis;

public class CycleDetectionAlgorithmTests
{
    [Fact]
    public void Should_Return_NoCycle_When_Graph_Is_Acycling()
    {
        // Arrange
        var graph = new GraphModel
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
                new Edge { SourceId = "A", TargetId = "B" },
                new Edge { SourceId = "B", TargetId = "C" },
                new Edge { SourceId = "C", TargetId = "D" },
            }
        };

        var algorithm = new CycleDetectionAlgorithm();

        // Act
        var result = algorithm.Execute(graph, "");

        // Assert
        Assert.True(result.Success);
        Assert.Equal("No cycles detected.", result.Message);
    }

    [Fact]
    public void Should_Detect_Cycle()
    {
        // Arrange
        var graph = new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A" },
                new Node { Id = "B" },
                new Node { Id = "C" }
            },
            Edges =
            {
                new Edge { SourceId = "A", TargetId = "B" },
                new Edge { SourceId = "B", TargetId = "C" },
                new Edge { SourceId = "C", TargetId = "A" },
            }
        };

        var algorithm = new CycleDetectionAlgorithm();

        // Act
        var result = algorithm.Execute(graph, "");

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Cycle detected.", result.Message);
    }
}