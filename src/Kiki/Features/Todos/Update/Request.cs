namespace Kiki.Features.Todos.Update;

using Common;
using Domain;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(
    TypeId<Todo> Id,
    string? Title,
    bool? Completed,
    int? Priority);