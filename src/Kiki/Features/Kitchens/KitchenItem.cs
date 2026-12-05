namespace Kiki.Features.Kitchens;

using Common;

internal sealed record KitchenItem(
    Kid Id,
    string Name,
    DateTimeOffset CreatedAt);