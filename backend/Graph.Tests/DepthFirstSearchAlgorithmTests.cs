using Graph.Algorithms.Traversal;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.Traversal;

public class DepthFirstSearchAlgorithmTests
{
    private readonly DepthFirstSearchAlgorithm _algorithm = new ();

    [Fact]
    public void Should_Visit_All_Reachable_Nodes()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Equal(6, result.VisitedNodes.Count);

        Assert.Contains("A", result.VisitedNodes);
        Assert.Contains("B", result.VisitedNodes);
        Assert.Contains("C", result.VisitedNodes);
        Assert.Contains("D", result.VisitedNodes);
        Assert.Contains("E", result.VisitedNodes);
        Assert.Contains("F", result.VisitedNodes);
    }

    [Fact]
    public void Should_Not_Visit_Unreachable_Nodes()
    {
        var graph = GraphModelRecreation.CreateGraph();

        graph.Edges.RemoveAll(e => e.SourceId == "C");

        var result = _algorithm.Execute(graph, "A");

        Assert.DoesNotContain("F", result.VisitedNodes);
    }

    [Fact]
    public void Should_Find_Path()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.NotEmpty(result.ShortestPath);
        Assert.Equal("A", result.ShortestPath.First());
        Assert.Equal("F", result.ShortestPath.Last());

        Assert.Equal(
            result.ShortestPath.Count - 1,
            result.TotalCost
        );
    }

    [Fact]
    public void Should_Record_VisitedEdges()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph,"A", "F");
        Assert.True(result.Success);
        Assert.NotEmpty(result.VisitedEdges);
    }

    [Fact]
    public void Should_Record_ExecutionSteps()
    {
        var graph = GraphModelRecreation.CreateGraph();
        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.NotEmpty(result.ExecutionSteps);

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "VisitedNode"
        );

        Assert.Contains(
            result.ExecutionSteps,
            step => step.Action == "RelaxEdge"
        );
    }
   

     [Fact]
    public void Should_Stop_When_Goal_Is_Found()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.Equal("F", result.VisitedNodes.Last());     
    }

  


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
