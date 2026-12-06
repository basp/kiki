using System.Text.Json;
using System.Text.Json.Serialization;
using FastEndpoints;
using Kiki.Common;
using Kiki.Common.Data;
using Kiki.Common.Json;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(ef =>
{
    var connectionStringName = builder
        .Configuration
        .GetValue<string>("ConnectionStringName")!;
    
    var connectionString = builder
        .Configuration
        .GetConnectionString(connectionStringName);
    
    ef.UseSqlite(connectionString);
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.UseKids();
    options.SerializerOptions
            .Converters
            .Add(new TypeIdJsonConverter());
    options.SerializerOptions.PropertyNamingPolicy =
        JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.DefaultIgnoreCondition =
        JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddFastEndpoints();

var app = builder.Build();
app.UseFastEndpoints();
app.Run();
