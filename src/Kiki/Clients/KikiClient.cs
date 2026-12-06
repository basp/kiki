namespace Kiki.Clients;

using Domain;
using Models;

public class KikiClient(Uri BaseAddress)
{
    private static readonly HttpClient httpClient =
        new();
    
    static KikiClient()
    {
    }

    public async Task<IEnumerable<Todo>> ListTodosAsync(
        CancellationToken ct = default)
    {
        httpClient.BaseAddress = BaseAddress;
        
        var response = await httpClient.GetAsync("todos", ct);
        var items = await response
            .Content
            .ReadFromJsonAsync<IEnumerable<Todo>>(ct);

        return items ?? [];
    }

    public async Task<TodoItem?> CreateTodoAsync(
        string description,
        CancellationToken ct = default)
    {
        httpClient.BaseAddress = BaseAddress;

        var request = new
        {
            description, 
        };
        
        var response = await httpClient.PostAsJsonAsync(
            "todos", 
            request,
            ct);
        
        var item = await response
            .Content
            .ReadFromJsonAsync<TodoItem>(ct);

        return item;
    }
}