using Graph.Core.Models;
namespace Graph.Core.Interfaces;
public interface IGraphAlgorithm
{
    GraphResult Execute(
        GraphModel graph,
        string startNodeId,
        string? goalNodeId = null);
}