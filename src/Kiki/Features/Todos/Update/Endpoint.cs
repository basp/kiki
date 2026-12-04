namespace Kiki.Features.Todos.Update;

using Common.Data;
using FastEndpoints;
using JetBrains.Annotations;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request, TodoItem>
{
    public override void Configure()
    {
        this.Patch("/todos/{id:guid}");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var item = db
            .Todos
            .FirstOrDefault(x => x.Id == req.Id);
        
        if (item is null)
        {
            await this.Send.NotFoundAsync(ct);
            return;
        }

        item.Title = req.Title ?? item.Title;
        item.Completed = req.Completed ?? item.Completed;
        item.Priority = req.Priority ?? item.Priority;

        // TODO:
        // I hate this `if`. Let's try to make it more functional. 
        if (!item.Completed && req.Completed == true)
        {
            item.CompletedAt = DateTimeOffset.UtcNow;
        }
        
        await db.SaveChangesAsync(ct);
        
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
internal sealed record Request(
    Guid Id,
    string? Title,
    bool? Completed,
    int? Priority);