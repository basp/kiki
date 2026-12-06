namespace Kiki.Features.Kitchens.Create;

using Common.Data;
using Domain;
using FastEndpoints;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request, KitchenItem>
{
    public override void Configure()
    {
        this.Post("/kitchens");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var item = new Kitchen
        {
            Name = req.Name,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        
        await db.Kitchens.AddAsync(item, ct);
        await db.SaveChangesAsync(ct);

        var response = new KitchenItem(
            item.Id,
            item.Name,
            item.CreatedAt);
        
        await this.Send.OkAsync(response, ct);
    }
}