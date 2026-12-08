namespace Kiki.Domain;

using TypedIds;

public class Ticket
{
    public TypeId<Ticket> Id { get; } = TypeId.New<Ticket>();
}