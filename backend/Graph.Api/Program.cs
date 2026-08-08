using Azure.Monitor.OpenTelemetry.Exporter;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using Graph.Algorithms.Factories;
using Graph.Core.Factories;
using Graph.Algorithms.Traversal;
using Graph.Core.Interfaces;
using Graph.Algorithms.ShortestPath;
using Graph.Algorithms.SpanningTree;
using Graph.Algorithms.Ordering;
using Graph.Algorithms.Analysis;
using Graph.Api.Interfaces;
using Graph.Api.Services;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddSingleton<IGraphAlgorithm, DepthFirstSearchAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, BreadthFirstSearchAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, DijkstraAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, BellmanFordAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, AStarAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, PrimAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, KruskalAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, KosarajuAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, TopologicalSortAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, CycleDetectionAlgorithm>();
builder.Services.AddSingleton<IGraphAlgorithm, FloydWarshallAlgorithm>();

builder.Services.AddSingleton<IGraphAlgorithmFactory, GraphAlgorithmFactory>();

builder.Services.AddSingleton<IBlobStorageService, BlobStorageService>();
builder.Services.AddSingleton<IQueueService, QueueService>();
builder.Services.AddSingleton<IGraphExecutionService, GraphExecutionService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();

builder.Services.AddOpenTelemetry()
    .UseFunctionsWorkerDefaults();
//    .UseAzureMonitorExporter();

builder.Build().Run();
