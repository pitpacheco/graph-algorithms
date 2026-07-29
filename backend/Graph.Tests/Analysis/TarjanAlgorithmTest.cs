using Graph.Algorithms.Analysis;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Analysis;

public class TarjanAlgorithmTest
{
    [Fact]
    public void Tarjan_Should_Find_One_StronglyConnectedComponent()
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
                new Edge { SourceId = "C", TargetId = "A" }
            }
        };

        var algorithm = new TarjanAlgorithm();

        // Act
        var result = algorithm.Execute(graph, "");

        // Assert
        Assert.True(result.Success);
        Assert.Single(result.StronglyConnectedComponents);
        Assert.Equal(3, result.StronglyConnectedComponents[0].Count);
    }

    [Fact]
    public void Tarjan_Should_Find_Two_StronglyConnectedComponents()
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
                new Edge { SourceId = "A", TargetId = "B" },
                new Edge { SourceId = "B", TargetId = "C" },
                new Edge { SourceId = "C", TargetId = "A" },

                new Edge { SourceId = "D", TargetId = "E" },
                new Edge { SourceId = "E", TargetId = "D" }
            }
        };

        var algorithm = new TarjanAlgorithm();

        // Act
        var result = algorithm.Execute(graph, "");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.StronglyConnectedComponents.Count);
    }
}
