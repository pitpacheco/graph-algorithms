

namespace Graph.Algorithms.Helpers;
public class PathBuilder
{
    public static List<string> Build(
        Dictionary<string, string?> previous,
        string goalNodeId
    )
    {
        var path = new List<string>();
        var currentNode = goalNodeId;

         while (currentNode != null)
        {
            path.Add(currentNode);
            currentNode = previous[currentNode];
        }
        path.Reverse();
        return path;
    }
}