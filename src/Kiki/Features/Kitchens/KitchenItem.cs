namespace Kiki.Features.Kitchens;

using Common;
using Domain;

internal sealed record KitchenItem(
    TypeId<Kitchen> Id,
    string Name,
    DateTimeOffset CreatedAt);