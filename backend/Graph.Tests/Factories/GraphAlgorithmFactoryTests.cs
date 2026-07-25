using Graph.Algorithms.Factories;
using Graph.Algorithms.Traversal;
using Graph.Core.Interfaces;
using Xunit;

namespace Graph.Tests.Factories;

public class GraphAlgorithmFactoryTests
{
    [Fact]
    public void Should_Return_DFS()
    {
        var algorithms = new List<IGraphAlgorithm>
        {
            new DepthFirstSearchAlgorithm(),
            new BreadthFirstSearchAlgorithm()
        };
        // Arrange
        var factory = new GraphAlgorithmFactory(algorithms);

        // Act
        var algorithm = factory.Create("dfs");
        var algorithm1 = factory.Create("bfs");
        // Assert
        Assert.IsType<DepthFirstSearchAlgorithm>(algorithm);
        Assert.IsNotType<BreadthFirstSearchAlgorithm>(algorithm);

        Assert.Throws<ArgumentException>(()=>
        {
            factory.Create("inexistente");
        });
    }
}