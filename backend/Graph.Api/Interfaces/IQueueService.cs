namespace Graph.Api.Interfaces;

public interface IQueueService
{
    Task SendMessageAsync<T>(T message);
}