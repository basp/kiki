namespace Kiki.Models;

using Domain;
using TypedIds;

public readonly record struct WorkspaceItem(
    TypeId<Workspace> Id,
    string Name,
    DateTimeOffset CreatedAt);