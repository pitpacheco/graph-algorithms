namespace Graph.Algorithms.Helpers;

public class UnionFind
{
    private readonly Dictionary<string, string> _parent = new();

    public UnionFind(IEnumerable<string> nodeIds)
    {
        foreach(string id in nodeIds)
        {
            _parent[id] = id;
        }
    }
    public string Find(string node)
    {
        if(_parent[node] == node)
            return node;

        return Find(_parent[node]);
    }

    public void Union(string node1, string node2)
    {
        var root1 = Find(node1);
        var root2 = Find(node2);

        if (root1 != root2)
        {
            _parent[root2] = root1;
        }
    }

    public bool Connected(string node1, string node2)
    {
        return Find(node1) == Find(node2);
    }
}