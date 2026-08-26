using Graph.Core.Factories;
using Graph.Core.Interfaces;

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
    }
}