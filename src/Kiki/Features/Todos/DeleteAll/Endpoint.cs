namespace Kiki.Features.Todos.DeleteAll;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    EndpointWithoutRequest<TodoItem[]>
{
    public override void Configure()
    {
        this.Delete("/todos");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        // Not ideal. Bulk delete would probably behove us.
        var items = await db.Todos.ToListAsync(ct);
        db.Todos.RemoveRange(items);
        await db.SaveChangesAsync(ct);
        await this.Send.NoContentAsync(ct);
    }
}