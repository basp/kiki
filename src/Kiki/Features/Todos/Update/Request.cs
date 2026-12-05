namespace Kiki.Features.Todos.Update;

using Common;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(
    ShortGuid Id,
    string? Title,
    bool? Completed,
    int? Priority);