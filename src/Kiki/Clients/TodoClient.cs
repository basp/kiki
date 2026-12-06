namespace Kiki.Clients;

using Common;
using Domain;
using Models;

public class TodoClient(Uri baseAddress) : ITodoClient
{
    public async Task<IEnumerable<TodoItem>> ListAllAsync(
        CancellationToken ct = default)
    {
        KikiClient.Http.BaseAddress = baseAddress;
        
        var response = await KikiClient.Http.GetAsync("todos", ct);
        var items = await response
            .Content
            .ReadFromJsonAsync<IEnumerable<TodoItem>>(
                KikiClient.JsonSerializerOptions, 
                ct);

        return items ?? [];
    }

    public async Task<IEnumerable<TodoItem>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var all = 
            await this.ListAllAsync(cancellationToken);
        return all.Where(x => !x.Completed);
    }

    public async Task<TodoItem?> CreateAsync(
        string description,
        int? priority = null,
        CancellationToken ct = default)
    {
        KikiClient.Http.BaseAddress = baseAddress;

        var request = new
        {
            description, 
            priority,
        };
        
        var response = await KikiClient.Http.PostAsJsonAsync(
            "todos", 
            request,
            ct);
        
        var item = await response
            .Content
            .ReadFromJsonAsync<TodoItem>(
                KikiClient.JsonSerializerOptions,
                ct);

        return item;
    }

    public async Task DeleteAsync(
        TypeId<Todo> id,
        CancellationToken ct = default)
    {
        KikiClient.Http.BaseAddress = baseAddress;
        
        var response = await KikiClient.Http.DeleteAsync(
            $"todos/{id}", 
            ct);
        
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAllAsync(CancellationToken ct = default)
    {
        KikiClient.Http.BaseAddress = baseAddress;

        var response = await KikiClient.Http.DeleteAsync(
            "todos", 
            ct);
        
        response.EnsureSuccessStatusCode();
    }
}