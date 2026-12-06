namespace Kiki.Features.Todos.Update;

using Common;
using Domain;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(
    TypeId<Todo> Id,
    string? Description,
    bool? Completed,
    int? Priority);