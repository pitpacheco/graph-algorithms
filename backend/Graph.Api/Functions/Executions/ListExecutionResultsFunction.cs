using Graph.Api.Interfaces;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Executions;

public class ListExecutionResultsFunction
{
    private readonly IBlobStorageService _storage;
    public ListExecutionResultsFunction(IBlobStorageService storage)
    {
        _storage = storage;
    }

    [Function("ListExecutionResults")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get",
                Route = "graphs/{graphId}/executions")]
                HttpRequest request,
                string graphId)
    {
        var executions = await _storage.ListExecutionResultsAsync(graphId);

        return new OkObjectResult(
            new ApiResponse
            {
               Success = true,
               Message = "Execution history loaded successfully.",
               Data = executions 
            });
    }
}