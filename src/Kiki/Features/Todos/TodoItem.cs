namespace Kiki.Features.Todos;

using Common;

internal sealed record TodoItem(
    Kid2 Id,
    string Title,
    bool Completed,
    int Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt = null);