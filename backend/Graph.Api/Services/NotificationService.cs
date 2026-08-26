using Graph.Api.Interfaces;
using Graph.Shared.Models;
using Microsoft.Extensions.Logging;

namespace Graph.Api.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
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