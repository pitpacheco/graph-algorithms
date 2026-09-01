using Graph.Api.Interfaces;
using Graph.Shared.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Graph.Api.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    [SignalROutput(HubName = "graphhub")]
    public SignalRMessageAction CreateExecutionNotification(ExecutionResultModel execution)
    {
        _logger.LogInformation("🔔 SignalR notification: {ExecutionId} -> {Status}", 
                execution.ExecutionId,
                execution.Status
        );

        return new SignalRMessageAction(
            "executionCompleted",
            new object []
            {
                execution
            }
        );
    }

    public Task NotifyExecutionAsync(ExecutionResultModel execution)
    {
        _logger.LogInformation(
            "Execution {ExecutionId} -> {Status}",
            execution.ExecutionId,
            execution.Status);
        return Task.CompletedTask;
    }
}