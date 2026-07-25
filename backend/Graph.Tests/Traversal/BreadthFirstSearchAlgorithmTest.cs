using Graph.Algorithms.Traversal;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Traversal;
public class BreadthFirstSearchAlgorithmTests
{
    [Fact]
    public void BFS_Should_Visit_All_Nodes()
    {
        // Arrange
        var graph = new GraphModel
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
            {
                new Edge { SourceId = "A", TargetId = "B", Weight = 1 },
                new Edge { SourceId = "A", TargetId = "C", Weight = 1 },
                new Edge { SourceId = "B", TargetId = "D", Weight = 1 },
                new Edge { SourceId = "B", TargetId = "E", Weight = 1 },
                new Edge { SourceId = "C", TargetId = "F", Weight = 1 }
            }
        };

        var bfs = new BreadthFirstSearchAlgorithm();

        // Act
        var result = bfs.Execute(graph, "A");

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
    public void Execute_ShouldReturnFailure_WhenStartNodeDoesNotExist()
    {
        // Arrange
        var graph = new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A", Label = "A" },
                new Node { Id = "B", Label = "B" }
            },
            Edges =
            {
                new Edge { SourceId = "A", TargetId = "B", Weight = 1 }
            }
        };

        var bfs = new BreadthFirstSearchAlgorithm();

        // Act
        var result = bfs.Execute(graph, "C");

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Start node C not found in the graph.", result.Message);
    }
}