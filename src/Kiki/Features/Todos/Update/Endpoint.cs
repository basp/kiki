namespace Kiki.Features.Todos.Update;

using Common.Data;
using Domain;
using FastEndpoints;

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
        item.Priority = req.Priority ?? item.Priority;
        item.CompletedAt = Endpoint.IfJustCompleted(item, req)
            ? DateTimeOffset.UtcNow
            : item.CompletedAt;
        // NOTE:
        // Make sure to update `CompletedAt` before updating `Completed`.
        // If you don't, the `IfJustCompleted` method will return `false`
        // when it should return `true`.
        item.Completed = req.Completed ?? item.Completed;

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

    private static bool IfJustCompleted(
        Todo item,
        Request request) =>
        !item.Completed && request.Completed == true;
}