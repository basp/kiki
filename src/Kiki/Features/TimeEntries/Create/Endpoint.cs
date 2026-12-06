namespace Kiki.Features.TimeEntries.Create;

using FastEndpoints;

internal sealed class Endpoint :
    Endpoint<Request>
{
    public override void Configure()
    {
        this.Post("/time_entries");
        this.AllowAnonymous();
    }

    public override Task HandleAsync(Request req, CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}