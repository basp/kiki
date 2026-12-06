namespace Kiki.Features.Kitchens.Retrieve;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request, KitchenItem>
{
    public override void Configure()
    {
        this.Get("/kitchens/{id}");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(
        Request req, 
        CancellationToken ct)
    {
        var item = await db.Kitchens
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == req.Id, ct);

        if (item is null)
        {
            await this.Send.NotFoundAsync(ct);
            return;
        }

        var response = new KitchenItem(
            item.Id,
            item.Name,
            item.CreatedAt);
        
        await this.Send.OkAsync(response, ct);
    }
}