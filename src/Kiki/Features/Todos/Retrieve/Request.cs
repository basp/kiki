namespace Kiki.Features.Todos.Retrieve;

using Common;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(ShortGuid Id);