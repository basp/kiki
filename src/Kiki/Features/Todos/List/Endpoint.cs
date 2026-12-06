namespace Kiki.Features.Todos.List;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    EndpointWithoutRequest<TodoItem[]>
{
    public override void Configure()
    {
        this.Get("/todos");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var items = await db
            .Todos
            .AsNoTracking()
            .OrderBy(x => x.Priority)
            .ToArrayAsync(ct);

        var response = items
            .Select(x => new TodoItem(
                x.Id,
                x.Description,
                x.Completed,
                x.Priority,
                x.CreatedAt,
                x.CompletedAt))
            .ToArray();
        
        await this.Send.OkAsync(response, ct);
    }
}