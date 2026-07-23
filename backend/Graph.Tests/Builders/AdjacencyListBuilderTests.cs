using Graph.Algorithms.Builders;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Builders;

public class AdjacencyListBuilderTests
{
    [Fact]
    public void Should_Create_Adjacency_List()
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
                new Edge
                {
                    SourceId = "A",
                    TargetId = "B",
                    Weight = 5
                },
                new Edge
                {
                    SourceId = "A",
                    TargetId = "C",
                    Weight = 2
                }
            }
        };

        // Act
        var adjacency = AdjacencyListBuilder.Build(graph);

        // Assert
        Assert.Equal(2, adjacency["A"].Count);
        Assert.Single(adjacency["B"]);
        Assert.Single(adjacency["C"]);
    }
}