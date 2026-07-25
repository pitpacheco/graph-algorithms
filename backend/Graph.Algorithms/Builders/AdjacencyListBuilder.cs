using Graph.Core.Models;

namespace Graph.Algorithms.Builders;
public class AdjacencyListBuilder
{
    public static Dictionary<string, List<Edge>> Build(GraphModel graph)
    {
        var adjacency = new Dictionary<string, List<Edge>>();

        // Crear una entrada para cada nodo en el grafo
        foreach(var node in graph.Nodes)
        {
            adjacency[node.Id] = new List<Edge>();
        }
        // Agregar las aristas a la lista de adyacencia
        foreach(var edge in graph.Edges)
        {
            adjacency[edge.SourceId].Add(edge);

            // Como por ahora trabajaremos con grafos No dirigidos,
            // agregamos tambien la arista inversa.
            adjacency[edge.TargetId].Add(new Edge 
            { 
                SourceId = edge.TargetId, 
                TargetId = edge.SourceId, 
                Weight = edge.Weight 
            });
        }
        return adjacency;
    }
}