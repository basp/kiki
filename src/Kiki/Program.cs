using FastEndpoints;
using Kiki.Common.Data;
using Kiki.Common.Json;
using Kiki.TypedIds.AspNetCore;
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
    options.SerializerOptions.UseKiki();
});

builder.Services.AddFastEndpoints();
builder.Services.AddTypeIdRouting();

var app = builder.Build();
app.UseFastEndpoints();
app.Run();
