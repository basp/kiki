namespace Kiki.Models;

using Domain;
using TypedIds;

public sealed record KitchenItem(
    TypeId<Kitchen> Id,
    string Name,
    DateTimeOffset CreatedAt);