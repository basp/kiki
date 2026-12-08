namespace Kiki.Clients;

using Domain;
using Models;
using TypedIds;

public interface ITodoClient
{
    public Task<IEnumerable<TodoItem>> ListAllAsync(
        CancellationToken ct = default);
    
    public Task<IEnumerable<TodoItem>> ListAsync(
        CancellationToken ct = default);
    
    public Task<TodoItem?> CreateAsync(
        string description,
        int? priority,
        CancellationToken ct = default);
    
    public Task DeleteAsync(
        TypeId<Todo> id,
        CancellationToken ct = default);
    
    public Task DeleteAllAsync(
        CancellationToken ct = default);
}