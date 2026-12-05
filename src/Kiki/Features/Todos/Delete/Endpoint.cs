namespace Kiki.Features.Todos.Delete;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request>
{
    public override void Configure()
    {
        this.Delete("/todos/{id}");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(
        Request req, 
        CancellationToken ct)
    {
        var item = await db.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == req.Id, 
                ct);

        if (item != null)
        {
            db.Todos.Remove(item);
            await db.SaveChangesAsync(ct);
        }
        
        await this.Send.NoContentAsync(ct);
    }
}