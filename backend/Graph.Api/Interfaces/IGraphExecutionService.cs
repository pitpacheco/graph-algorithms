namespace Graph.Api.Interfaces;

using Graph.Shared.Messages;

public interface IGraphExecutionService
{
    Task ExecuteAsync(ExecuteGraphMessage message);
}