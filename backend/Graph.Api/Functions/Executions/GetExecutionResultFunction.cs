using Graph.Api.Interfaces;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Executions;

public class GetExecutionResultFunction
{
    private readonly IBlobStorageService _storage;
    public GetExecutionResultFunction(IBlobStorageService storage)
    {
        _storage = storage;
    }

    [Function("GetExecutionResult")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "graphs/{graphId}/executions/{executionId}")]
        HttpRequest request,
        string graphId,
        string executionId)
    {
        var execution = await _storage.GetExecutionResultAsync(graphId, executionId);
        if (execution == null)
        {
            return new NotFoundObjectResult(
                new ApiResponse
                {
                    Success = false,
                    Message = "Execution not found."
                });
        }

        return new OkObjectResult(
            new ApiResponse
            {
                Success = true,
                Message = "Execution loaded successfully.",
                Data = execution
            }
        );
        
    }
}