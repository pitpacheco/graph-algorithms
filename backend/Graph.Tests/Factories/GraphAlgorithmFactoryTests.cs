using Graph.Algorithms.Factories;
using Graph.Algorithms.Traversal;
using Xunit;

namespace Graph.Tests.Factories;

public class GraphAlgorithmFactoryTests
{
    [Fact]
    public void Should_Return_DFS()
    {
        // Arrange
        var factory = new GraphAlgorithmFactory();

        // Act
        var algorithm = factory.Create("dfs");

        // Assert
        Assert.IsType<DepthFirstSearchAlgorithm>(algorithm);
    }
}