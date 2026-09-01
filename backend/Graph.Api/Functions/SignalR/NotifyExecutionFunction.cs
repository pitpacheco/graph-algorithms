using Graph.Shared.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace Graph.Api.Functions.SignalR;

public class NotifyExecutionFunction
{
    [Function("NotifyExecution")]
    [SignalROutput(HubName = "graphhub")]
    public async Task<SignalRMessageAction> Run(
        [HttpTrigger(
            AuthorizationLevel.Function, "post")] HttpRequestData request)
    {
        var execution = await request.ReadFromJsonAsync<ExecutionResultModel>();

        if(execution == null)
        {
            throw new InvalidOperationException("Execution payload is required.");
        }

        return new SignalRMessageAction(
            "executionCompleted",
            new object[]
            {
                execution
            });
    }
}