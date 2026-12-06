namespace Kiki.Cli.Commands.Todos;

using System.CommandLine;
using Clients;

public class List : Command
{
    public List() :
        base("list", "List todos.")
    {
    }
}