namespace Kiki.Models;

using Common;
using Domain;

public sealed record TodoItem(
    TypeId<Todo> Id,
    string Description,
    bool Completed,
    int Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt = null);