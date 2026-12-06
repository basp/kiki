namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using System.Text.Json;
using Clients;

public class List : Command
{
    public List(
        IKikiClient kiki, 
        JsonSerializerOptions jsonSerializerOptions) :
        base("list", "List incomplete todos.")
    {
        this.SetAction(async (_, ct) =>
        {
            var items = await kiki
                .Todos
                .ListAsync(ct);
            var json = JsonSerializer.Serialize(
                items, 
                jsonSerializerOptions);
            Console.WriteLine(json);
        });
    }
}