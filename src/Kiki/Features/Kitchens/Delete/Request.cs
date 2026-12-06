namespace Kiki.Features.Kitchens.Delete;

using Common;
using Domain;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(TypeId<Kitchen> Id);
