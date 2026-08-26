using Graph.Api.Interfaces;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Graphs;

public class DeleteGraphFunction
{
    private readonly IBlobStorageService _storage;

    public DeleteGraphFunction(IBlobStorageService storage)
    {
        _storage = storage;
    }

    [Function("DeleteGraph")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "graphs/{graphId}")]
        HttpRequest request,
        string graphId)
    {
        var deleted = await _storage.DeleteGraphAsync(graphId);

        if (!deleted)
        {
            return new NotFoundObjectResult(
                new ApiResponse
                {
                    Success = false,
                    Message = "Graph not found."
                });
        }

        return new OkObjectResult(
            new ApiResponse
            {
                Success = true,
                Message = "Graph deleted successfully."
            });
    }
}