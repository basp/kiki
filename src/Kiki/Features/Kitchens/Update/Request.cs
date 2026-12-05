namespace Kiki.Features.Kitchens.Update;

using Common;
using JetBrains.Annotations;

[UsedImplicitly]
internal sealed record Request(
    Kid Id,
    string? Name);