using FastEndpoints;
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
    options.SerializerOptions.UseKiki();
});

builder.Services.AddFastEndpoints();

var app = builder.Build();
app.UseFastEndpoints();
app.Run();
