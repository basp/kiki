namespace Kiki.Domain;

using Common;

public class Ticket
{
    public TypeId<Ticket> Id { get; } = TypeId.New<Ticket>();
}