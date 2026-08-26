using Graph.Api.Interfaces;
using Graph.Core.Factories;
using Graph.Shared.Messages;
using Graph.Shared.Models;
using Graph.Shared.Enums;

namespace Graph.Api.Services;

public class GraphExecutionService : IGraphExecutionService
{
    private readonly IBlobStorageService _blobStorage;
    private readonly IGraphAlgorithmFactory _factory;
    private readonly INotificationService _notification;

    public GraphExecutionService(
        IBlobStorageService blobStorage,
        IGraphAlgorithmFactory factory,
        INotificationService notification)
    {
        _blobStorage = blobStorage;
        _factory = factory;
        _notification = notification;
    }

    public async Task ExecuteAsync(ExecuteGraphMessage message)
    {
        Console.WriteLine("🔥 GRAPH EXECUTION SERVICE INICIADO");
        Console.WriteLine($"GraphId: {message.GraphId}");
        Console.WriteLine($"Algorithm: {message.Algorithm}");

        var execution = new ExecutionResultModel
        {
          ExecutionId = Guid.NewGuid().ToString("N"),
          GraphId = message.GraphId,
          Algorithm = message.Algorithm,
          StartNodeId = message.StartNodeId,
          GoalNodeId = message.GoalNodeId,
          ExecutedAt = DateTime.UtcNow,
          Status = ExecutionStatus.Running 
        };
        try
        {   // 1. Cargar grafo
            Console.WriteLine("➡️ Paso 1: cargando grafo");
            var graph = await _blobStorage.GetGraphAsync(message.GraphId);
            Console.WriteLine("➡️ Paso 2: grafo cargado");
            if (graph == null)
                throw new InvalidOperationException($"Graph {message.GraphId} not found.");
        
            Console.WriteLine($"➡️ Nodos: {graph.Nodes.Count}");
            Console.WriteLine($"➡️ Edges: {graph.Edges.Count}");

            Console.WriteLine("➡️ Paso 3: creando algoritmo");

            var algorithm = _factory.Create(message.Algorithm);
            
            Console.WriteLine($"➡️ Algoritmo creado: {algorithm.Name}");

            Console.WriteLine("➡️ Paso 4: ejecutando algoritmo");

            execution.Result = algorithm.Execute(
                graph,
                message.StartNodeId,
                message.GoalNodeId);

            Console.WriteLine("➡️ Paso 5: algoritmo terminado");

            execution.Status = ExecutionStatus.Completed;

            Console.WriteLine("➡️ Paso 6: guardando resultado");
            await _blobStorage.SaveExecutionResultAsync(execution);
            Console.WriteLine("✅ Resultado guardado");

            Console.WriteLine("➡️ Paso 7: notificando");
            await _notification.NotifyExecutionAsync(execution);

            Console.WriteLine("🎉 GRAPH EXECUTION SERVICE TERMINADO");

        }
        catch(Exception ex)
        {
            Console.WriteLine("❌ ERROR EN GRAPH EXECUTION SERVICE");
            Console.WriteLine(ex);

            execution.Status = ExecutionStatus.Failed;
            execution.ErrorMessage = ex.ToString();

            await _blobStorage.SaveExecutionResultAsync(execution);

            throw;
        }
    }

}