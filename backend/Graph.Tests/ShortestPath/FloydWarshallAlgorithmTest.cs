using Graph.Algorithms.ShortestPath;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.ShortestPath;
public class FloydWarshallAlgorithmTest
{
    [Fact]
    public void FloydWarshall_Should_Find_Shortest_Path()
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
                new Edge { SourceId = "A", TargetId = "B", Weight = 5 },
                new Edge { SourceId = "A", TargetId = "C", Weight = 2 },
                new Edge { SourceId = "B", TargetId = "D", Weight = 1 },
                new Edge { SourceId = "C", TargetId = "D", Weight = 3 }
            }
        };

        var algorithm = new FloydWarshallAlgorithm();

        // Act
        var result = algorithm.Execute(graph, "A", "D");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(5, result.TotalCost);
        Assert.Equal(
            new[] { "A", "C", "D" },
            result.ShortestPath);
    }
}