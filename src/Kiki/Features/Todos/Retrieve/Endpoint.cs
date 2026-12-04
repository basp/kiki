namespace Kiki.Features.Todos.Retrieve;

using Common.Data;
using FastEndpoints;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;

internal sealed class Endpoint(AppDbContext db) :
    Endpoint<Request>
{
    public override void Configure()
    {
        this.Get("/todos/{id:guid}");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var item = await db.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == req.Id, ct);
        
        if (item is null)
        {
            await this.Send.NotFoundAsync(ct);
            return;
        }
        
        var response = new TodoItem(
            item.Id,
            item.Title,
            item.Completed,
            item.Priority,
            item.CreatedAt,
            item.CompletedAt);
        
        await this.Send.OkAsync(response, ct);
    }
}

[UsedImplicitly]
internal sealed record Request(Guid Id);