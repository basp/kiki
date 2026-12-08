namespace Kiki.Domain;

using TypedIds;

public class Todo
{
    public TypeId<Todo> Id { get; } = TypeId.New<Todo>();

    public string Description { get; set; } = null!;

    public bool Completed { get; set; }

    public int Priority { get; set; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? CompletedAt { get; set; }
}