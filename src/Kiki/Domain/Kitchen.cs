namespace Kiki.Domain;

using Common;

public class Kitchen
{
    public Kid Id { get; } = Kid.New();

    public string Name { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; init; }
}