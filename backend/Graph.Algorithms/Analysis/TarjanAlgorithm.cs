using Graph.Algorithms.Helpers;
using Graph.Core.Interfaces;
using Graph.Core.Models;

namespace Graph.Algorithms.Analysis;

public class TarjanAlgorithm : IGraphAlgorithm
{
    public string Name => "tarjan";

    public GraphResult Execute(GraphModel graph, string startNodeId, string? goalNodeId = null)
    {
        if (graph.Nodes.Count == 0)
        {
            return new GraphResult
            {
                Success = false,
                Message = "The graph is empty."
            };
        }

        var index = new Dictionary<string, int>();
        var lowLink = new Dictionary<string, int>();

        var stack = new Stack<string>();
        var onStack = new HashSet<string>();

        var components = new List<List<string>>();

        int currentIndex = 0;
        
        foreach (var node in graph.Nodes)
        {
            if(!index.ContainsKey(node.Id))
            {
                StrongConnect(
                    graph,
                    node.Id,
                    index,
                    lowLink,
                    stack,
                    onStack,
                    components,
                    ref currentIndex
                );
            }
        }

        return new GraphResult
        {
            Success = true,
            Message = $"{components.Count} strongly connected components found.",
            StronglyConnectedComponents = components
        };
    }

    private void StrongConnect(GraphModel graph, string current, Dictionary<string, int> index, Dictionary<string, int> 
                               lowLink, Stack<string> stack, HashSet<string> onStack, List<List<string>> components, ref int currentIndex)
    {
        index[current] = currentIndex;
        lowLink[current] = currentIndex;
        currentIndex++;

        stack.Push(current);
        onStack.Add(current);
        
        var neighbors = GraphHelper.GetNeighbors(graph, current);
        
        foreach(var neighbor in neighbors)
        {
            if(!index.ContainsKey(neighbor))
            {
                StrongConnect(
                    graph,
                    neighbor,
                    index, 
                    lowLink,
                    stack,
                    onStack,
                    components,
                    ref currentIndex
                );

                lowLink[current] = Math.Min(
                    lowLink[current],
                    lowLink[neighbor]
                );
            }else if (onStack.Contains(neighbor))
            {
                lowLink[current] = Math.Min(
                    lowLink[current],
                    index[neighbor]
                );
            }

        }

        if(lowLink[current] == index[current])
        {
            var component = new List<string>();

            while(true)
            {
                var node = stack.Pop();
                onStack.Remove(node);
                component.Add(node);
                if (node == current)
                    break;
            }
            components.Add(component);
        }
    }
}