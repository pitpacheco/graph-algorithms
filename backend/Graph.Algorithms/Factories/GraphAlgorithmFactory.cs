using Graph.Algorithms.Traversal;
using Graph.Algorithms.ShortestPath;
using Graph.Core.Factories;
using Graph.Core.Interfaces;
using Graph.Algorithms.SpanningTree;
using Graph.Algorithms.Ordering;

namespace Graph.Algorithms.Factories;
public class GraphAlgorithmFactory : IGraphAlgorithmFactory
{
    private readonly Dictionary<string, IGraphAlgorithm> _algorithms;
    public GraphAlgorithmFactory(IEnumerable<IGraphAlgorithm> algorithms)
    {
        _algorithms = algorithms.ToDictionary(
            algorithm => algorithm.Name.ToLowerInvariant(),
            algorithm => algorithm
        );
    }
    public IGraphAlgorithm Create(string algorithm)
    {
        if (_algorithms.TryGetValue(algorithm.ToLowerInvariant(), out var graphAlgorithm))
        {
            return graphAlgorithm;
        }
        throw new ArgumentException($"Algorithm '{algorithm} is not supported.");
        // return algorithm.ToLower() switch
        // {
        //     "dfs" => new DepthFirstSearchAlgorithm(),
        //     "bfs" => new BreadthFirstSearchAlgorithm(),
        //     "dijkstra" => new DijkstraAlgorithm(),
        //     "bellman-ford" => new BellmanFordAlgorithm(),
        //     "astar" => new AStarAlgorithm(),
        //     "prim" => new PrimAlgorithm(),
        //     "kruskal" => new KruskalAlgorithm(),
        //     "topologicalsort" => new TopologicalSortAlgorithm(),
        //     _ => throw new ArgumentException($"Algorithm '{algorithm}' is not supported.")
        // };
    }
}