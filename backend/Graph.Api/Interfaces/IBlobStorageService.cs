using Graph.Core.Models;
using Graph.Shared;
using Graph.Shared.Models;
using Microsoft.Identity.Client.Extensibility;

namespace Graph.Api.Interfaces;

public interface IBlobStorageService
{
    Task SaveGraphAsync(string graphId, GraphModel graph);
    Task<GraphModel?> GetGraphAsync(string graphId);
    Task<IEnumerable<string>> ListGraphsAsync();
    Task<bool> DeleteGraphAsync(string graphId);
    Task<bool> ExistsAsync(string graphId);
    Task SaveGraphResultAsync(string graphId, string algorithm, GraphResult result);
    Task SaveExecutionResultAsync(ExecutionResultModel execution);
    Task<IEnumerable<ExecutionResultModel>> ListExecutionResultsAsync(string graphId);
    Task<ExecutionResultModel?> GetExecutionResultAsync(string graphId, string executionId);
}