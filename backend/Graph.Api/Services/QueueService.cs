using System.Text;
using System.Text.Json;
using Azure.Storage.Queues;
using Graph.Api.Interfaces;
using Graph.Shared.Messages;
using Microsoft.Extensions.Configuration;

namespace Graph.Api.Services;

public class QueueService : IQueueService
{
    private readonly QueueClient _queue;

    public QueueService(IConfiguration configuration)
    {
        var connectionString =
            configuration["AzureWebJobsStorage"] 
            ?? throw new Exception("AzureWebJobsStorage not configured.");

        _queue = new QueueClient(
            connectionString,
            "graph-executions");

        _queue.CreateIfNotExists();
    }

    public async Task SendMessageAsync<T>(T message)
    {
        var json = JsonSerializer.Serialize(message);
        Console.WriteLine($"Enviando =====>: {json}");
        Console.WriteLine(json.ToString());
        await _queue.SendMessageAsync(json);
        var properties = await _queue.GetPropertiesAsync();
        Console.WriteLine($"!!!😀😀 Mensajes en cola: {properties.Value.ApproximateMessagesCount}");
    }
}