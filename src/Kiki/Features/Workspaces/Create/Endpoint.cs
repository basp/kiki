namespace Kiki.Features.Workspaces.Create;

using Common.Data;
using Domain;
using FastEndpoints;
using JetBrains.Annotations;
using Models;

internal sealed class Endpoint(AppDbContext db) :
    Endpoint<Request, WorkspaceItem>
{
    public override void Configure()
    {
        this.Post("/workspaces");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var workspace = new Workspace
        {
            Name = req.Name,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        
        await db.Workspaces.AddAsync(workspace, ct);
        await db.SaveChangesAsync(ct);

        var response = new WorkspaceItem(
            workspace.Id,
            workspace.Name,
            workspace.CreatedAt);

        await this.Send.OkAsync(response, ct);
    }
}

[UsedImplicitly]
internal sealed record Request(string Name);