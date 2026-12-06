namespace Kiki.Clients;

using Common;
using Domain;
using Models;

public interface ITodoClient
{
    public Task<IEnumerable<TodoItem>> ListAllAsync(
        CancellationToken cancellationToken = default);
    
    public Task<IEnumerable<TodoItem>> ListAsync(
        CancellationToken cancellationToken = default);
    
    public Task<TodoItem?> CreateAsync(
        string description,
        int? priority,
        CancellationToken cancellationToken = default);
    
    public Task DeleteAsync(
        TypeId<Todo> id,
        CancellationToken cancellationToken = default);
    
    public Task DeleteAllAsync(
        CancellationToken ct = default);
}