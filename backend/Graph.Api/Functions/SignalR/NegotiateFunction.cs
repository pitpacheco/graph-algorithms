using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace Graph.Api.Functions.SignalR;

public class NegotiateFunction
{
    [Function("Negotiate")]
    public async Task<HttpResponseData> Execute(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")]
        HttpRequestData request,
        [SignalRConnectionInfoInput(
            HubName = "graphhub",
            ConnectionStringSetting = "AzureSignalRConnectionString")]
            SignalRConnectionInfo connectionInfo)
    {
        var response = request.CreateResponse();
        await response.WriteAsJsonAsync(connectionInfo);
        return response;
    }
}