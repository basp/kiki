namespace Kiki.Domain;

using Common;

public class Workspace
{
    public TypeId<Workspace> Id { get; } = TypeId.New<Workspace>();

    public string Name { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
    
    public ICollection<TimeEntry> TimeEntries { get; } = 
        new List<TimeEntry>();
}