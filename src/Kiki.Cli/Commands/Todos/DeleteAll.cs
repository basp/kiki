namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using Clients;
using JetBrains.Annotations;

public class DeleteAll : Command
{
    public DeleteAll(IKikiClient kiki) :
        base(
            "delete-all",
            "Delete all todos.")
    {
        this.SetAction(async (_, ct) =>
        {
            await kiki.Todos.DeleteAllAsync(ct);
        });
    }
}