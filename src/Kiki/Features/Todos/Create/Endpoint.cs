namespace Kiki.Features.Todos.Create;

using Common.Data;
using Domain;
using FastEndpoints;
using Models;

internal sealed class Endpoint(AppDbContext db) : 
    Endpoint<Request, TodoItem>
{
    public override void Configure()
    {
        this.Post("/todos");
        this.AllowAnonymous();
    }

    public override async Task HandleAsync(
        Request req, 
        CancellationToken ct)
    {
        var item = new Todo
        {
            Description = req.Description,
            Priority = req.Priority ?? 0,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        
        await db.Todos.AddAsync(item, ct);
        await db.SaveChangesAsync(ct);

        var response = new TodoItem(
            item.Id,
            item.Description,
            item.Completed,
            item.Priority,
            item.CreatedAt);
        
        await this.Send.OkAsync(response, ct);
    }
}