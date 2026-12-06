namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using System.Globalization;
using Common;
using Domain;

public class Delete : Command
{
    public Delete() :
        base("delete", "Delete a todo.")
    {
        var id = new Argument<TypeId<Todo>>("id")
        {
            Description = "The id of the todo to delete.",
            CustomParser = result =>
                TypeId.Parse<Todo>(
                    result.Tokens[0].Value,
                    CultureInfo.InvariantCulture),
        };

        this.Add(id);
    }
}