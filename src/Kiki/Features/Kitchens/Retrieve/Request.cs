namespace Kiki.Features.Kitchens.Retrieve;

using Common;
using Domain;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(TypeId<Kitchen> Id);