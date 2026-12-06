namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;

public class Create : Command
{
    public Create() :
        base("create", "Create a todo.")
    {
        var description = new Argument<string>("description")
        {
            Description = "The description of the todo.",
        };

        this.Add(description);
    }
}