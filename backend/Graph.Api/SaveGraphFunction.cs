using System.Text.Json;
using Graph.Api.Interfaces;
using Graph.Core.Models;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api;

public class SaveGraphFunction
{
    private readonly IBlobStorageService _storage;

    public SaveGraphFunction(IBlobStorageService storage)
    {
        _storage = storage;
    }

    [Function("SaveGraph")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "graphs/{graphId}")]
        HttpRequest request,
        string graphId)
    {
        using var reader = new StreamReader(request.Body);

        var body = await reader.ReadToEndAsync();

        var graph = JsonSerializer.Deserialize<GraphModel>(
            body,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        
        if (graph == null)
        {
            return new BadRequestObjectResult(
                new ApiResponse
                {
                    Success = false,
                    Message = "Invalid graph."
                }
            );
        }
        if (string.IsNullOrWhiteSpace(graphId))
        {
            return new BadRequestObjectResult(
                new ApiResponse
                {
                    Success = false,
                    Message = "GraphId is required."
                });
        }

        if(graph.Nodes.Count == 0)
        {
            return new BadRequestObjectResult(
                new ApiResponse
                {
                    Success = false,
                    Message = "Graph has no nodes."
                });
        }

        await _storage.SaveGraphAsync(graphId, graph);

        return new OkObjectResult(
            new ApiResponse
            {
                Success = true,
                Message = "Graph saved successfully."
            }
        );
    }
}