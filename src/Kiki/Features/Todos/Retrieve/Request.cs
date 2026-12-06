namespace Kiki.Features.Todos.Retrieve;

using Common;
using Domain;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(TypeId<Todo> Id);