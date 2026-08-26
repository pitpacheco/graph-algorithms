using System.Text;
using System.Text.Json;
using System.Windows.Markup;
using Graph.Shared.Messages;
using Microsoft.Azure.Functions.Worker;

namespace Graph.Api.Functions.Test;

public class QueueTestFunction
{
    // [Function("QueueTestFunction")]
    // public void Run(
    //     [QueueTrigger("graph-executions")] ExecuteGraphMessage message)
    // {
    //     var json = JsonSerializer.Serialize(message);
    //     var bytes = Encoding.UTF8.GetBytes(json);
    //     var base64 = Convert.ToBase64String(bytes);
    //     Console.WriteLine($"QUEUE OK: {base64}");
    //     Console.WriteLine("😀😀😀 QUEUE TEST FUNCIONA 😀😀😀");
    //     Console.WriteLine(base64);
    // }
}