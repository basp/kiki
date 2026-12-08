namespace Kiki.Models;

using Domain;
using TypedIds;

public sealed record TodoItem(
    TypeId<Todo> Id,
    string Description,
    bool Completed,
    int Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt = null);