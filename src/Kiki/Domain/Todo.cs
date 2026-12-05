namespace Kiki.Domain;

using Common;

public class Todo
{
    public Kid2 Id { get; } = Kid2.New();

    public string Title { get; set; } = null!;

    public bool Completed { get; set; }

    public int Priority { get; set; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? CompletedAt { get; set; }
}