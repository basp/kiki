using Kiki.TypeId;
using System.CommandLine;
using System.Text.Json;
using JetBrains.Annotations;
using Kiki.TypeId.Json;

const string DevelopmentBaseAdress = "http://localhost:5299/"; 

var rootCommand = new RootCommand("Kiki CLI");

var todos = new Command(
    "todos", 
    "Manage your todos.");

var listTodos = new Command(
    "list", 
    "List your todos.");

var baseAddress = new Uri(DevelopmentBaseAdress);
var http = new HttpClient();
http.BaseAddress = baseAddress;

listTodos.SetAction(async (_, ct) =>
{
    var response = await http.GetAsync("todos", ct);
    response.EnsureSuccessStatusCode();
    var content = await response.Content.ReadAsStringAsync(ct);
    Console.WriteLine(content);
});

var createTodo = new Command(
    "create", 
    "Create a new todo.");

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
    var typed = TypeId<Test>.New(uuid);
    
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

rootCommand.Add(todos);
rootCommand.Add(typeIds);

var parseResult = rootCommand.Parse(args);
await parseResult.InvokeAsync();

[UsedImplicitly]
class Test
{
    
}

