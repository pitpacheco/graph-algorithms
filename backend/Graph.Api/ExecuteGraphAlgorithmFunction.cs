using System.IO;
using System.Text.Json;
using Graph.Core.Factories;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Graph.Api;

public class ExecuteGraphAlgorithmFunction
{
    private readonly ILogger<ExecuteGraphAlgorithmFunction> _logger;
    private readonly IGraphAlgorithmFactory _factory;

    public ExecuteGraphAlgorithmFunction(
        ILogger<ExecuteGraphAlgorithmFunction> logger,
        IGraphAlgorithmFactory factory)
    {
        _logger = logger;
        _factory = factory;
    }

    [Function("ExecuteGraphAlgorithm")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        string body = await reader.ReadToEndAsync();
        var graphRequest = JsonSerializer.Deserialize<GraphExecutionRequest>(
            body,
            new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
        if (graphRequest == null)
        {
            return new BadRequestObjectResult(new ApiResponse
            {
                Success = false,
                Message = "Invalid request body.",
                Data = null
            });
        }
        _logger.LogInformation("Executing algorithm {Algorithm}", graphRequest.Algorithm);
        var algorithm = _factory.Create(graphRequest.Algorithm);

        var result = algorithm.Execute(
            graphRequest.Graph, 
            graphRequest.StartNodeId, 
            graphRequest.GoalNodeId);
        return new OkObjectResult(new ApiResponse
        {
            Success = true,
            Message = "Function executed successfully.",
            Data = result
        });
    }
}