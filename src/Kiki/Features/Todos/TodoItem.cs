namespace Kiki.Features.Todos;

internal sealed record TodoItem(
    Guid Id,
    string Title,
    bool Completed,
    int Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt = null);