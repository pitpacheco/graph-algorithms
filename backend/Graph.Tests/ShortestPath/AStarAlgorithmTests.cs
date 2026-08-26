
using Graph.Algorithms.ShortestPath;

namespace Graph.Tests.ShortestPath;

public class AStarAlgorithmTests()
{
    private AStarAlgorithm _algorithm = new();
    public void Should_Find_Path()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A", "F");

        Assert.True(result.Success);
        Assert.NotEmpty(result.ShortestPath);
        Assert.Equal("A", result.ShortestPath.First());
        Assert.Equal("F", result.ShortestPath.Last());
    }
    public void Should_Verify_Total_Cost() 
    {
        var graph = GraphModelRecreation.CreateGraph();
        
        var result = _algorithm.Execute(graph, "A","F");

        Assert.True(result.Success);
        Assert.NotEmpty(result.ShortestPath);
        Assert.Equal(result.ShortestPath.Count -1,
                     result.TotalCost);
    }
    public void Should_Fail_When_Start_Node_Does_Not_Exist()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "X", "D");

        Assert.False(result.Success);
        Assert.Contains("Start node", result.Message);
    }
    public void Should_Fail_When_Goal_Node_Does_Not_Exist()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A", "X");

        Assert.False(result.Success);
        Assert.Contains("Goal node", result.Message);
    }
    public void Should_Fail_When_Goal_Is_Unreachable()
    {
        var graph = GraphModelRecreation.CreateGraph();

        graph.Edges.RemoveAll(e => e.TargetId == "D");

        var result = _algorithm.Execute(graph, "A", "D");

        Assert.False(result.Success);
        Assert.Contains("No path", result.Message);
    }
    public void Should_Visit_All_Nodes()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A");

        Assert.True(result.Success);
        Assert.Equal(6, result.VisitedNodes.Count);
    }
    public void Should_Find_Shortest_Path()
    {
        var graph = GraphModelRecreation.CreateGraph();

        var result = _algorithm.Execute(graph, "A", "D");

        Assert.True(result.Success);
        Assert.Equal(["A", "B", "D"], result.ShortestPath);
        Assert.Equal(5, result.TotalCost);
    }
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
}