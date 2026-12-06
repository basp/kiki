namespace Kiki.Features.Kitchens.Update;

using Common.Data;
using FastEndpoints;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request>
{
    public override void Configure()
    {
        this.Patch("/kitchens/{id}");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(
        Request req, 
        CancellationToken ct)
    {
        var item = db.Kitchens
            .FirstOrDefault(x => x.Id == req.Id);

        if (item is null)
        {
            await this.Send.NotFoundAsync(ct);
            return;
        }

        item.Name = req.Name ?? item.Name;
        await db.SaveChangesAsync(ct);

        var response = new KitchenItem(
            item.Id,
            item.Name,
            item.CreatedAt);
        
        await this.Send.OkAsync(response, ct);
    }
}