namespace Kiki.Features.Todos.Update;

using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(
    Guid Id,
    string? Title,
    bool? Completed,
    int? Priority);