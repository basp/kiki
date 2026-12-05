namespace Kiki.Features.Todos.Delete;

using Common;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(ShortGuid Id);