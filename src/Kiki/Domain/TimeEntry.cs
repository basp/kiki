namespace Kiki.Domain;

using TypedIds;

public class TimeEntry
{
    public TypeId<TimeEntry> Id { get; } = TypeId.New<TimeEntry>();

    public TypeId<Workspace> WorkspaceId { get; set; }

    public string Description { get; set; } = null!;

    public DateTimeOffset StartedAt { get; init; }
    
    public DateTimeOffset? StoppedAt { get; set; }
    
    public DateTimeOffset CreatedAt { get; init; }

    public Workspace Workspace { get; init; } = null!;
}