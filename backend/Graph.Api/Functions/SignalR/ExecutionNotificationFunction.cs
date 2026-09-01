using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Graph.Api.Functions.SignalR;

public class ExecutionNotificationFunction
{
    private readonly ILogger<ExecutionNotificationFunction> _logger;

    public ExecutionNotificationFunction(ILogger<ExecutionNotificationFunction> logger)
    {
        _logger = logger;
    }

    [Function("ExecutionNotification")]
    [SignalROutput(HubName = "graphhub")]
    public SignalRMessageAction Run([QueueTrigger("graph-executions")] string message)
    {
        _logger.LogInformation(
            "SignalR notification: {Message}",
            message);
        
        return new SignalRMessageAction(
            "executionCompleted",
            new object[]
            {
                message
            });
    }
}