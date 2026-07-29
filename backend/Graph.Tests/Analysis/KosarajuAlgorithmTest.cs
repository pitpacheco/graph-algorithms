using Graph.Algorithms.Helpers;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Analysis;

public class KosarajuAlgorithmTest
{
    [Fact]
    public void Transpose_Should_Reverse_All_Edges()
    {
        var graph = new GraphModel
        {
            Nodes =
            {
                new Node { Id = "A" },
                new Node { Id = "B" }
            },
            Edges =
            {
                new Edge
                {
                    SourceId = "A",
                    TargetId = "B",
                    Weight = 1
                }
            }
        };

        var result = GraphHelper.BuildTranspose(graph);

        Assert.Single(result.Edges);

        Assert.Equal("B", result.Edges[0].SourceId);

        Assert.Equal("A", result.Edges[0].TargetId);
    }
}