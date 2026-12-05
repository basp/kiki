using FastEndpoints;
using Kiki.Common.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(ef =>
{
    var connectionString = builder
        .Configuration
        .GetConnectionString("DefaultConnection");
    
    ef.UseSqlite(connectionString);
});

builder.Services.AddFastEndpoints();

var app = builder.Build();
app.UseFastEndpoints();
app.Run();
