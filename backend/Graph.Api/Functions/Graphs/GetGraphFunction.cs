using Graph.Api.Interfaces;
using Graph.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Graphs;

public class GetGraphFunction
{
    private readonly IBlobStorageService _blobStorage;
    public GetGraphFunction(IBlobStorageService blobStorage)
    {
        _blobStorage = blobStorage;
    }

    [Function("GetGraph")]
    public async Task<IActionResult> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = "graphs/{graphId}")]
            HttpRequest request, string graphId)
    {
        var graph = await _blobStorage.GetGraphAsync(graphId);
        if(graph == null)
        {
            return new NotFoundObjectResult(new
            ApiResponse{
               Success = false,
               Message = "Graph not found." 
            });
        }

        return new OkObjectResult(new ApiResponse
        {
            Success = true,
            Message = "Graph loaded successfully.",
            Data = graph   
        });
    }
}