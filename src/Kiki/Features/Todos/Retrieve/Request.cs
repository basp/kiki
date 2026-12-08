namespace Kiki.Features.Todos.Retrieve;

using Domain;
using JetBrains.Annotations;
using TypedIds;

[UsedImplicitly]
internal sealed record Request(TypeId<Todo> Id);