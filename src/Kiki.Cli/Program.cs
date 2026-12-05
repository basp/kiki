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

todos.Add(listTodos);
todos.Add(createTodo);

rootCommand.Add(todos);

var parseResult = rootCommand.Parse(args);
await parseResult.InvokeAsync();