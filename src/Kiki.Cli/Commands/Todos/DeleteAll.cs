namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;

public class DeleteAll : Command
{
    public DeleteAll() :
        base(
            "delete-all",
            "Delete all todos.")
    {
    }
}