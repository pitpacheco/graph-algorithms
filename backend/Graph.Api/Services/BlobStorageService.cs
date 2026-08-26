using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Windows.Markup;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Graph.Api.Interfaces;
using Graph.Core.Models;
using Graph.Shared.Models;
using Microsoft.Extensions.Configuration;

namespace Graph.Api.Services;

public class BlobStorageService : IBlobStorageService
{
    private const string ContainerName = "graphs";

    private readonly BlobContainerClient _container;
    private readonly BlobServiceClient _serviceClient;
    private const string ExecutionContainerName = "executions";
    private readonly BlobContainerClient _executionContainer;

    public BlobStorageService(IConfiguration configuration)
    {
        var connectionString =
            configuration["AzureWebJobsStorage"]
            ?? throw new Exception("AzureWebJobsStorage not configured.");
        
        Console.WriteLine("🔥🔥🔥 BLOB STORAGE INIT 🔥🔥🔥");
        Console.WriteLine($"ConnectionString: {connectionString}");

        _serviceClient = new BlobServiceClient(connectionString);

        _container = _serviceClient.GetBlobContainerClient(ContainerName);

        _container.CreateIfNotExistsAsync()
                    .GetAwaiter()
                    .GetResult();
        _executionContainer = _serviceClient.GetBlobContainerClient(ExecutionContainerName);
        _executionContainer.CreateIfNotExists();

        Console.WriteLine($"Graphs container: {_container.Name}");
        Console.WriteLine($"Executions container: {_executionContainer.Name}");
    }

    public async Task SaveGraphAsync(string graphId, GraphModel graph)
    {
        var blob = _container.GetBlobClient($"{graphId}.json");
        var json = JsonSerializer.Serialize(
            graph,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));

        await blob.UploadAsync(stream, overwrite: true);
        var properties = await blob.GetPropertiesAsync();
        Console.WriteLine($"📦 Blob size: {properties.Value.ContentLength} bytes");
    }

    public async Task<GraphModel?> GetGraphAsync(string graphId)
    {
        var blob = _container.GetBlobClient($"{graphId}.json");

        if (!await blob.ExistsAsync())
            return null;

        var download = await blob.DownloadContentAsync();

        return JsonSerializer.Deserialize<GraphModel>(
            download.Value.Content.ToString(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }


     public async Task<IEnumerable<string>> ListGraphsAsync()
    {
        var graphs = new List<string>();
        await foreach (var blob in _container.GetBlobsAsync())
        {
            graphs.Add(Path.GetFileNameWithoutExtension(blob.Name));
        }
        return graphs;
    }
    public async Task<bool> DeleteGraphAsync(string graphId)
    {
        var blob = _container.GetBlobClient($"{graphId}.json");
        var response = await blob.DeleteIfExistsAsync();
        return response.Value;
    }

    public async Task<bool> ExistsAsync(string graphId)
    {
        var blob = _container.GetBlobClient($"{graphId}.json");
        return await blob.ExistsAsync();
    }

    public async Task SaveGraphResultAsync(string graphId, string algorithm, GraphResult result)
    {
        var container = _serviceClient.GetBlobContainerClient("executions");
        await container.CreateIfNotExistsAsync();
        var blob = container.GetBlobClient($"{graphId}-{algorithm}.json");
        var json = JsonSerializer.Serialize(result,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
        using var stream = new MemoryStream(
            Encoding.UTF8.GetBytes(json)
        );

        await blob.UploadAsync(stream, overwrite: true);
    }

    public async Task SaveExecutionResultAsync(ExecutionResultModel execution)
    {
        Console.WriteLine("🔥🔥🔥 SAVE EXECUTION RESULT 🔥🔥🔥");

        Console.WriteLine($"GraphId: {execution.GraphId}");
        Console.WriteLine($"ExecutionId: {execution.ExecutionId}");
        
        string blobName = $"{execution.GraphId}/{execution.ExecutionId}.json";

        Console.WriteLine($"Container: executions");
        Console.WriteLine($"Blob: {blobName}");

        var blob = _executionContainer.GetBlobClient(blobName);
        
        var json = JsonSerializer.Serialize(
            execution,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
        
        Console.WriteLine("JSON:");
        Console.WriteLine(json);

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        Console.WriteLine("➡️ Subiendo blob...");

        await blob.UploadAsync(stream, overwrite: true);

        Console.WriteLine("✅✅✅ BLOB GUARDADO ✅✅✅");

        var exists = await blob.ExistsAsync();

        Console.WriteLine(
        $"🔎 Verificación inmediata: blob existe = {exists}");
    }

    public async Task<IEnumerable<ExecutionResultModel>> ListExecutionResultsAsync(string graphId)
    {
        var results = new List<ExecutionResultModel>();
        var prefix = $"{graphId}/";
        var options = new GetBlobsOptions{ Prefix = prefix};
        await foreach(var blob in _executionContainer.GetBlobsAsync(options))
        {
            var client = _executionContainer.GetBlobClient(blob.Name);
            var download = await client.DownloadContentAsync();
            var execution = JsonSerializer.Deserialize<ExecutionResultModel>(
                download.Value.Content.ToString(),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            if (execution != null)
                results.Add(execution);
        }
        return results.OrderByDescending(x => x.ExecutedAt);
    }

    public async Task<ExecutionResultModel?> GetExecutionResultAsync(string graphId, string executionId)
    {
        var blob = _executionContainer.GetBlobClient($"{graphId}/{executionId}.json");
        if(!await blob.ExistsAsync())
            return null;
        var download = await blob.DownloadContentAsync();

        return JsonSerializer.Deserialize<ExecutionResultModel>(
            download.Value.Content.ToString(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }
}