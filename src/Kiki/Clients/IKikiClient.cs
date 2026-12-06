namespace Kiki.Clients;

public interface IKikiClient
{
    public ITodoClient Todos { get; }
}