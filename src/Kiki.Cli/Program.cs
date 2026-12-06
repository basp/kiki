using System.CommandLine;
using System.Globalization;
using System.Text.Json;
using JetBrains.Annotations;
using Kiki.Clients;
using Kiki.Common;
using Kiki.Common.Json;
using Kiki.Domain;

var DevelopmentBaseAdress = new Uri("http://localhost:5299/");

var jsonOptions = KikiJsonSerializerOptions.Create(writeIndented: true);

var rootCommand = new RootCommand("Kiki CLI");

var todos = new Command(
    "todos", 
    "Manage your todos.");

var listTodos = new Command(
    "list", 
    "List your todos.");

listTodos.SetAction(async (_, ct) =>
{
    var client = new KikiClient(DevelopmentBaseAdress);
    var items = await client.ListTodosAsync(ct);
    Console.WriteLine(JsonSerializer.Serialize(items, jsonOptions)); 
});

var createTodoDescriptionArgument =
    new Argument<string>("description")
    {
        Description = "The description for the todo item.",
    };

var createTodoPriorityOption =
    new Option<int>("priority")
    {
        Description = "The priority of the todo item.",
    };

var createTodo = new Command(
    "create", 
    "Create a new todo.");

createTodo.SetAction(async (parseResult, ct) =>
{
    var description = parseResult.GetValue(createTodoDescriptionArgument)!;
    var client = new KikiClient(DevelopmentBaseAdress);
    var item = await client.CreateTodoAsync(description, ct);
    Console.WriteLine(item!.Id.Uuid);
    Console.WriteLine(item.Description);
});

createTodo.Add(createTodoDescriptionArgument);
createTodo.Add(createTodoPriorityOption);

var deleteTodo = new Command(
    "delete",
    "Deletes a todo item.");

var deleteTodoIdArgument =
    new Argument<TypeId<Todo>>("id")
    {
        Description = "The id of the todo item.",
        CustomParser = result => 
            TypeId.Parse<Todo>(
                result.Tokens[0].Value,
                CultureInfo.InvariantCulture),
    };

deleteTodo.Add(deleteTodoIdArgument);

deleteTodo.SetAction(async (parseResult, ct) =>
{
    var id = parseResult.GetValue(deleteTodoIdArgument)!;
    var client = new KikiClient(DevelopmentBaseAdress);
    await client.DeleteTodoAsync(id, ct);
});

var typeIds = new Command(
    "type-ids",
    "Play around with type ids.");

var createTypeId = new Command(
    "create",
    "Create a new type id.");

var prefixOption = new Option<string>(
    "--prefix")
{
    Description = "The prefix of the type id.",
};

createTypeId.Add(prefixOption);

createTypeId.SetAction(async (parseResult, _) =>
{
    var prefix = parseResult.GetValue(prefixOption);
    var typeId = TypeId.New(prefix ?? string.Empty);
    Console.WriteLine(typeId);
    await Task.CompletedTask;
});

typeIds.Add(createTypeId);

var testTypeId = new Command(
    "test",
    "For sandboxing.");

testTypeId.SetAction(async (_, _) =>
{
    var uuid = Guid.CreateVersion7();
    var untyped = TypeId.New("test", uuid);
    var typed = TypeId.New<Test>();
    
    Console.WriteLine($"Untyped: {untyped}");
    Console.WriteLine($"Typed  : {typed}");
    Console.WriteLine($"Untyped: {untyped.GetHashCode()}");
    Console.WriteLine($"Typed  : {typed.GetHashCode()}");
    
    var jsonOptions = new JsonSerializerOptions();
    jsonOptions.Converters.Add(new TypeIdJsonConverter());

    var untypedJson = JsonSerializer.Serialize(untyped, jsonOptions);
    var typedJson = JsonSerializer.Serialize(typed, jsonOptions);
    
    Console.WriteLine($"Untyped: {untypedJson}");
    Console.WriteLine($"Typed  : {typedJson}");

    var untypedObj = new
    {
        id = untyped,
        name = "untyped",
    };

    var typedObj = new
    {
        id = typed,
        name = "typed",
    };

    untypedJson = JsonSerializer.Serialize(untypedObj, jsonOptions);
    typedJson = JsonSerializer.Serialize(typedObj, jsonOptions);
    
    Console.WriteLine($"Untyped: {untypedJson}");
    Console.WriteLine($"Typed  : {typedJson}");
    
    await Task.CompletedTask;
});

typeIds.Add(testTypeId);

todos.Add(listTodos);
todos.Add(createTodo);
todos.Add(deleteTodo);

rootCommand.Add(todos);
rootCommand.Add(typeIds);

var parseResult = rootCommand.Parse(args);
await parseResult.InvokeAsync();

[UsedImplicitly]
class Test
{
    
}

