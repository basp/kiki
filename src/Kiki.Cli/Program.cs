using System.CommandLine;
using Kiki.Clients;
using Kiki.Common.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var DevelopmentBaseAdress = new Uri("http://localhost:5299/");
var client = new KikiClient(DevelopmentBaseAdress);
var jsonSerializerOptions = KikiJsonSerializerOptions
    .Create(writeIndented: true);

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(jsonSerializerOptions);
builder.Services.AddSingleton<IKikiClient>(client);

builder.Services.AddTransient<Kiki.Cli.Commands.Todos.Main>();
builder.Services.AddTransient<Kiki.Cli.Commands.Todos.Create>();
builder.Services.AddTransient<Kiki.Cli.Commands.Todos.List>();
builder.Services.AddTransient<Kiki.Cli.Commands.Todos.Delete>();
builder.Services.AddTransient<Kiki.Cli.Commands.Todos.DeleteAll>();

builder.Services.AddSingleton(sp =>
{
    var root = new RootCommand("Kiki CLI")
    {
        sp.GetRequiredService<Kiki.Cli.Commands.Todos.Main>(),
    };

    var baseAddressArgument = new Argument<Uri>("base-address")
    {
        Description = "The base address of the Kiki API",
    };
    
    root.Add(baseAddressArgument);

    return root;
});

var host = builder.Build();
var rootCommand = host.Services.GetRequiredService<RootCommand>();
var parseResult = rootCommand.Parse(args);
await parseResult.InvokeAsync();