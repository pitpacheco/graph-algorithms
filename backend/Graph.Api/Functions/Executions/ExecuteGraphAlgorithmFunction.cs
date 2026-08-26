using System.Text.Json;
using Graph.Api.Interfaces;
using Graph.Api.Services;
using Graph.Shared;
using Graph.Shared.Enums;
using Graph.Shared.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Executions;

public class ExecuteGraphAlgorithmFunction
{
    private readonly IQueueService _queue;
    private readonly IBlobStorageService _blobStorage;

    public ExecuteGraphAlgorithmFunction(IQueueService queue, IBlobStorageService blobStorage)
    {
        _queue = queue;
        _blobStorage = blobStorage;
    }

    [Function("ExecuteGraphAlgorithm")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        string body = await reader.ReadToEndAsync();
        var requestModel = JsonSerializer.Deserialize<GraphExecutionRequest>(
            body,
            new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
        if (requestModel == null)
        {
            return new BadRequestObjectResult(new ApiResponse
            {
                Success = false,
                Message = "Invalid request body.",
                Data = null
            });
        }
        var graphId = Guid.NewGuid().ToString();
        await _blobStorage.SaveGraphAsync(graphId, requestModel.Graph);
        var message = new ExecuteGraphMessage
        {
            GraphId = graphId,
            Algorithm = requestModel.Algorithm,
            StartNodeId = requestModel.StartNodeId,
            GoalNodeId = requestModel.GoalNodeId,
            CreatedAt = DateTime.UtcNow
        }; 
        await _queue.SendMessageAsync(message);
        return new AcceptedResult(
            "",
            new ApiResponse
        {
            Success = true,
            Message = "Execution queued. esta en la cola ahora que pasa",
            Data = new
            {
                GraphId = graphId,
                Status = ExecutionStatus.Queued
            }
        });
    }
}