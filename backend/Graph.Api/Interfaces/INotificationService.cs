namespace Graph.Api.Interfaces;

using Graph.Shared.Models;

public interface INotificationService
{
    Task NotifyExecutionAsync(ExecutionResultModel execution);
}