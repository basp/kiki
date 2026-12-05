namespace Kiki.Domain;

using Common;

public class Todo
{
    public ShortGuid Id { get; } = ShortGuid.New();

    public string Title { get; set; } = null!;

    public bool Completed { get; set; }

    public int Priority { get; set; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? CompletedAt { get; set; }
}