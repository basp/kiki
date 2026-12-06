namespace Kiki.Features.TimeEntries.List;

using FastEndpoints;

public class Endpoint :
    EndpointWithoutRequest<object[]>
{
    public override void Configure()
    {
        this.Get("/time_entries");
        this.AllowAnonymous();
    }

    public override Task HandleAsync(CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}