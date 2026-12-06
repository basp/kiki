namespace Kiki.Models;

using Common;
using Domain;

public sealed record KitchenItem(
    TypeId<Kitchen> Id,
    string Name,
    DateTimeOffset CreatedAt);