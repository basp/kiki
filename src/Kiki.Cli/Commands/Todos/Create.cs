namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using System.Text.Json;
using Clients;

public class Create : Command
{
    public Create(
        IKikiClient kiki,
        JsonSerializerOptions jsonSerializerOptions) :
        base("create", "Create a todo.")
    {
        var descriptionArgument = new Argument<string>("description")
        {
            Description = "The description of the todo.",
        };

        this.Add(descriptionArgument);
        
        this.SetAction(async (parseResult, ct) =>
        {
            var description = parseResult.GetValue(descriptionArgument)!;
            var result = await kiki
                .Todos
                .CreateAsync(
                    description,
                    priority: 0,
                    cancellationToken: ct);
            var json = JsonSerializer.Serialize(
                result, 
                jsonSerializerOptions);
            Console.WriteLine(json);
        });
    }
}