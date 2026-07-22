using Graph.Core.Models;

namespace Graph.Core.Models;
public class GraphModel {
    public List<Node> Nodes { get; set; } = new();
    public List<Edge> Edges { get; set; } = new();
}