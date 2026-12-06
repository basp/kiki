namespace Kiki.Features.Workspaces.List;

using Common.Data;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Models;

internal sealed class Endpoint(AppDbContext db) :
    EndpointWithoutRequest<WorkspaceItem[]>
{
    public override void Configure()
    {
        this.Get("/workspaces");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var items = await db
            .Workspaces
            .AsNoTracking()
            .ToArrayAsync(ct);

        var response = items
            .Select(x => new WorkspaceItem(
                x.Id,
                x.Name,
                x.CreatedAt))
            .ToArray();

        await this.Send.OkAsync(response, ct);
    }
}