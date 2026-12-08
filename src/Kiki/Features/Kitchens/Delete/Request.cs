namespace Kiki.Features.Kitchens.Delete;

using Domain;
using JetBrains.Annotations;
using TypedIds;

[UsedImplicitly]
internal sealed record Request(TypeId<Kitchen> Id);
