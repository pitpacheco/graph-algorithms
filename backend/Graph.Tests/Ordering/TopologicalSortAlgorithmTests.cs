using Graph.Algorithms.Ordering;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Ordering;

public class TopologicalSortAlgorithmTests
{
    [Fact]
    public void TopologicalSort_Should_Return_Valid_Order()
    {
        // Arrange
        var graph = new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A" },
                new Node { Id = "B" },
                new Node { Id = "C" },
                new Node { Id = "D" },
                new Node { Id = "E" }
            },
            Edges =
            {
                new Edge {SourceId = "A", TargetId = "B"},
                new Edge {SourceId = "A", TargetId = "C"},
                new Edge {SourceId = "B", TargetId = "D"},
                new Edge {SourceId = "C", TargetId = "D"},
                new Edge {SourceId = "D", TargetId = "E"}
            }
        };

        var algorithm = new TopologicalSortAlgorithm();
        
        // Act
        var result = algorithm.Execute(graph, "");
        
        // Assert
        Assert.True(result.Success);

        Assert.Equal(5, result.Path.Count);
        Assert.Equal("A", result.Path[0]);
        Assert.Equal("E", result.Path[^1]);
    }

    [Fact]
    public void TopologicalSort_Should_Fail_When_Graph_Has_Cycle()
    {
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
                new Edge { SourceId = "C", TargetId = "A" }
            }
        };

        var algorithm = new TopologicalSortAlgorithm();

        var result = algorithm.Execute(graph,"" );
        Assert.False(result.Success);
        Assert.Equal("The graph contains a cycle.", result.Message);
    }
}