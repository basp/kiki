using FastEndpoints;
using Kiki.Common;
using Kiki.Common.Data;
using Microsoft.EntityFrameworkCore;

const string DefaultConnectionString = "Default";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(ef =>
{
    var connectionString = builder
        .Configuration
        .GetConnectionString(DefaultConnectionString);
    
    ef.UseSqlite(connectionString);
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.UseKindIds();

    // options
    //     .SerializerOptions
    //     .Converters
    //     .Add(new ShortGuidJsonConverter());
});

builder.Services.AddFastEndpoints();

var app = builder.Build();
app.UseFastEndpoints();
app.Run();
