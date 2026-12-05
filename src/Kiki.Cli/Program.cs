using System.CommandLine;

var rootCommand = new RootCommand("Kiki CLI");

var todos = new Command(
    "todos", 
    "Manage your todos.");

var listTodos = new Command(
    "list", 
    "List your todos.");

var createTodo = new Command(
    "create", 
    "Create a new todo.");

var kid = new Command(
    "kid",
    "Play around with kind ids.");

var createKid = new Command(
    "create",
    "Create a new kind id.");

kid.Add(createKid);

todos.Add(listTodos);
todos.Add(createTodo);

rootCommand.Add(todos);
rootCommand.Add(kid);

var parseResult = rootCommand.Parse(args);
await parseResult.InvokeAsync();