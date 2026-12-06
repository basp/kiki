namespace Kiki.Features.Workspaces;

using Common;
using Domain;

public readonly record struct WorkspaceItem(
    TypeId<Workspace> Id,
    string Name,
    DateTimeOffset CreatedAt);