namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;

public class Main : Command
{
    public Main(
        Create create,
        List list,
        Delete delete,
        DeleteAll deleteAll) :
        base("todos", "Manage todos.")
    {
        this.Add(create);
        this.Add(list);
        this.Add(delete);
        this.Add(deleteAll);
    }
}