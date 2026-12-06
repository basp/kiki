namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using System.Text.Json;
using Clients;

public class ListAll : Command
{
    public ListAll(
        IKikiClient kiki,
        JsonSerializerOptions jsonSerializerOptions) :
        base("list-all", "List all todos.")
    {
        this.SetAction(async (_, ct) =>
        {
            var items = await kiki
                .Todos
                .ListAllAsync(ct);
            var json = JsonSerializer.Serialize(
                items, 
                jsonSerializerOptions);
            Console.WriteLine(json);
        });
    }
}