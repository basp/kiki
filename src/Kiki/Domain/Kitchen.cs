namespace Kiki.Domain;

using TypedIds;

public class Kitchen
{
    public TypeId<Kitchen> Id { get; } = TypeId.New<Kitchen>();

    public string Name { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
}