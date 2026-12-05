namespace Kiki.Features.Kitchens.Delete;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request> 
{
    public override void Configure()
    {
        this.Delete("/kitchens/{id}");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(
        Request req, 
        CancellationToken ct)
    {
        var kitchen = await db.Kitchens
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == req.Id, 
                ct);

        if (kitchen is not null)
        {
            db.Kitchens.Remove(kitchen);
            await db.SaveChangesAsync(ct);
        }
        
        await this.Send.NoContentAsync(ct);
    }
}