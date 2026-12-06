namespace Kiki.Features.Kitchens.Update;

using Common;
using Domain;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(
    TypeId<Kitchen> Id,
    string? Name);