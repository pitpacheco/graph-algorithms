using Graph.Api.Interfaces;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Graphs;

public class ListGraphsFunction
{
    private readonly IBlobStorageService _storage;

    public ListGraphsFunction(IBlobStorageService storage)
    {
        _storage = storage;
    }

    [Function("ListGraphs")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "graphs")]
        HttpRequest request)
    {
        var graphs = await _storage.ListGraphsAsync();
        return new OkObjectResult(
            new ApiResponse
            {
                Success = true,
                Message = "Graphs loaded successfully.",
                Data = graphs   
            });
    }
}