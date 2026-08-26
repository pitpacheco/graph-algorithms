using Graph.Algorithms.SpanningTree;
using Graph.Core.Models;
using Xunit;

namespace Graph.Tests.SpanningTree;

public class PrimAlgorithmTests
{
    private readonly PrimAlgorithm _algorithm = new();
    [Fact]
    public void Prim_Should_Build_Minimum_Spanning_Tree()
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


    [Fact] 
    public void Should_Build_Minimum_Spanning_Tree() 
    { 
        var graph = CreateGraphModel(); 
        var result = _algorithm.Execute(graph, "A"); 
        Assert.True(result.Success); 
        Assert.Equal(3, result.SpanningTree.Count); 
    } 
    
    [Fact] 
    public void Should_Calculate_Total_Cost() 
    { 
        var graph = CreateGraphModel(); 
        var result = _algorithm.Execute(graph, "A"); 
        Assert.True(result.Success); 
        Assert.Equal( 
            result.SpanningTree.Sum(e => e.Weight), 
            result.TotalCost ); 
    } 
        
    [Fact] 
    public void Should_Fail_When_Start_Node_Does_Not_Exist() 
    { 
        var graph = CreateGraphModel(); 
        var result = _algorithm.Execute(graph, "X"); 
        Assert.False(result.Success); 
        Assert.Contains("Start node", result.Message); 
    } 
    
    [Fact] 
    public void Should_Fail_When_Graph_Is_Not_Connected() 
    { 
        var graph = CreateGraphModel(); 
        graph.Edges.RemoveAll(e => e.SourceId == "C" || e.TargetId == "C" ); 
        var result = _algorithm.Execute(graph, "A"); 
        Assert.False(result.Success); 
        Assert.Contains("not connected", result.Message); 
    } 
    
    [Fact] 
    public void Should_Record_All_Visited_Nodes() 
    { 
        var graph = CreateGraphModel(); 
        var result = _algorithm.Execute(graph, "A"); 
        Assert.True(result.Success); 
        Assert.Equal( graph.Nodes.Count, result.VisitedNodes.Count ); 
    }

    private GraphModel CreateGraphModel()
    {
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
        return graph;
    }
}