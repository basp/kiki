namespace Kiki.Domain;

using TypeId;

public class Workspace
{
    public TypeId<Workspace> Id { get; } = TypeId.New<Workspace>();

    public string Name { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
}