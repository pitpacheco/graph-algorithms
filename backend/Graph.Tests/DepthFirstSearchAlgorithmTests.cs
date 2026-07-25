using Graph.Algorithms.Traversal;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Traversal;

public class DepthFirstSearchAlgorithmTests
{
    [Fact]
    public void DFS_Should_Visit_All_Nodes()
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
                new Edge { SourceId = "A", TargetId = "C" },
                new Edge { SourceId = "B", TargetId = "D" }
            }
        };

        var dfs = new DepthFirstSearchAlgorithm();

        var result = dfs.Execute(graph, "A");

        // Assert
        Assert.Equal(4, result.VisitedNodes.Count);

        Assert.Contains("A", result.VisitedNodes);
        Assert.Contains("B", result.VisitedNodes);
        Assert.Contains("C", result.VisitedNodes);
        Assert.Contains("D", result.VisitedNodes);
    }
}
