namespace Kiki.Features.Kitchens.List;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    EndpointWithoutRequest<KitchenItem[]>
{
    public override void Configure()
    {
        this.Get("/kitchens");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var items = await db.Kitchens
            .AsNoTracking()
            .ToArrayAsync(ct);

        var response = items
            .Select(x => new KitchenItem(
                x.Id,
                x.Name,
                x.CreatedAt))
            .ToArray();

        await this.Send.OkAsync(response, ct);
    }
}