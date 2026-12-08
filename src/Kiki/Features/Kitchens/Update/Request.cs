namespace Kiki.Features.Kitchens.Update;

using Domain;
using JetBrains.Annotations;
using TypedIds;

[UsedImplicitly]
internal sealed record Request(
    TypeId<Kitchen> Id,
    string? Name);