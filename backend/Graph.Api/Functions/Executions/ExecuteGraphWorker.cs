using Graph.Api.Interfaces;
using Graph.Shared.Messages;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Graph.Api.Functions.Executions;

public class ExecuteGraphWorker
{
    private readonly IGraphExecutionService _service;
    private readonly ILogger<ExecuteGraphWorker> _logger;

    public ExecuteGraphWorker(IGraphExecutionService service, ILogger<ExecuteGraphWorker> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function("ExecuteGraphWorker")]
    public async Task Run(
        [QueueTrigger("graph-executions")]
        ExecuteGraphMessage message)
    {
        try
        {
            Console.WriteLine("Se esta ejecutando el worker...");
            Console.WriteLine("🔥🔥🔥 EXECUTE GRAPH WORKER INICIADO 🔥🔥🔥");
            await _service.ExecuteAsync(message);
            Console.WriteLine("✅✅✅ EXECUTE GRAPH WORKER TERMINÓ ✅✅✅");
        }catch(Exception ex)
        {
            _logger.LogError(ex, "Error processing graph {GraphId}", message.GraphId);
            throw;
        }
    } 
}