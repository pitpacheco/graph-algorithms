using Graph.Algorithms.SpanningTree;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.SpanningTree;

public class KruskalAlgorithmTests
{
    [Fact]
    public void Kruskal_Should_Build_Minimum_Spanning_Tree()
    {
        // Arrange
        var graph = new GraphModel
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
                new Edge { SourceId = "A", TargetId = "C", Weight = 6 },
                new Edge { SourceId = "B", TargetId = "C", Weight = 3 },
                new Edge { SourceId = "B", TargetId = "D", Weight = 5 },
                new Edge { SourceId = "C", TargetId = "D", Weight = 4 }
            }
        };

        var prim = new PrimAlgorithm();

        // Act
        var result = prim.Execute(graph, "A");

        // Assert
        Assert.True(result.Success);

        Assert.Equal(3, result.SpanningTree.Count);

        Assert.Equal(9, result.TotalCost);
    }
}