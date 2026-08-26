using Graph.Core.Models;

namespace Graph.Tests;

public class GraphModelRecreation()
{
    public static GraphModel CreateGraph()
    {
        return new GraphModel
        {           
            Nodes =
                [
                    new Node { Id = "A", Label = "A" },
                    new Node { Id = "B", Label = "B" },
                    new Node { Id = "C", Label = "C" },
                    new Node { Id = "D", Label = "D" },
                    new Node { Id = "E", Label = "E" },
                    new Node { Id = "F", Label = "F" }
                ],
            Edges =
                [
                    new Edge { SourceId = "A", TargetId = "B", Weight = 2 },
                    new Edge { SourceId = "A", TargetId = "C", Weight = 5 },
                    new Edge { SourceId = "B", TargetId = "D", Weight = 3 },
                    new Edge { SourceId = "B", TargetId = "E", Weight = 1 },
                    new Edge { SourceId = "C", TargetId = "F", Weight = 2 }
                ]
        };
    }
}