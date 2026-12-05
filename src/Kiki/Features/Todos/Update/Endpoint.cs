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
        item.CompletedAt = Endpoint.GetCompletedAt(item, req);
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

    private static DateTimeOffset? GetCompletedAt(
        Todo item,
        Request request)
    {
        // Client decided this item wasn't done after all.
        // Return indeterminate completion time (`null`).
        if (Endpoint.JustUncompleted(item, request))
        {
            return null;
        }

        // Client decided this item was completed.
        // Return the current time offset (in UTC).
        if (Endpoint.JustCompleted(item, request))
        {
            return DateTimeOffset.UtcNow;
        }

        // Client just changed title or something unrelated to completion.
        // Return the existing completion time offset (if any).
        return item.CompletedAt; 
    }

    private static bool JustUncompleted(
        Todo item,
        Request request) =>
        item.Completed && request.Completed == false;

    private static bool JustCompleted(
        Todo item,
        Request request) =>
        !item.Completed && request.Completed == true;
}