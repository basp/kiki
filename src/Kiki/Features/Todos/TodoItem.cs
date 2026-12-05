namespace Kiki.Features.Todos;

using Common;

internal sealed record TodoItem(
    Kid Id,
    string Title,
    bool Completed,
    int Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt = null);