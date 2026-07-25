using Graph.Core.Interfaces;

namespace Graph.Core.Factories;

public interface IGraphAlgorithmFactory
{
    IGraphAlgorithm Create(string algorithm);
}
