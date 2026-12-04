namespace Kiki.Features.Todos.Create;

using JetBrains.Annotations;

[UsedImplicitly]
public sealed record Request(string Title, int? Priority);