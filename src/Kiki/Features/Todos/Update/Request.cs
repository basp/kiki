namespace Kiki.Features.Todos.Update;

using Domain;
using JetBrains.Annotations;
using TypedIds;

[UsedImplicitly]
internal sealed record Request(
    TypeId<Todo> Id,
    string? Description,
    bool? Completed,
    int? Priority);