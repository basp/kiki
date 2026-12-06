namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using System.Globalization;
using Clients;
using Common;
using Domain;

public class Delete : Command
{
    public Delete(IKikiClient kiki) :
        base("delete", "Delete a todo.")
    {
        var idArgument = new Argument<TypeId<Todo>>("id")
        {
            Description = "The id of the todo to delete.",
            CustomParser = result =>
                TypeId.Parse<Todo>(
                    result.Tokens[0].Value,
                    CultureInfo.InvariantCulture),
        };

        this.Add(idArgument);
        
        this.SetAction(async (parseResult, ct) =>
        {
            var id = parseResult.GetValue(idArgument);
            await kiki.Todos.DeleteAsync(id, ct);
        });
    }
}