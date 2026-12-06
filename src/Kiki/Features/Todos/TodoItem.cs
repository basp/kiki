namespace Kiki.Features.Todos;

using Common;
using Domain;

internal sealed record TodoItem(
    TypeId<Todo> Id,
    string Title,
    bool Completed,
    int Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt = null);