namespace Kiki.Domain;

using Common;

public class TimeEntry
{
    public TypeId<TimeEntry> Id { get; } = TypeId.New<TimeEntry>();

    public string Description { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
}