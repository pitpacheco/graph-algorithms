using Graph.Algorithms.Traversal;
using Graph.Core.Factories;
using Graph.Core.Interfaces;

namespace Graph.Algorithms.Factories;
public class GraphAlgorithmFactory : IGraphAlgorithmFactory
{
    public IGraphAlgorithm Create(string algorithm)
    {
        return algorithm.ToLower() switch
        {
            "dfs" => new DepthFirstSearchAlgorithm(),
            _ => throw new ArgumentException($"Algorithm '{algorithm}' is not supported.")
        };
    }
}