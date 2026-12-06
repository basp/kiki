namespace Kiki.Clients;

using Domain;
using Models;

public class KikiClient(Uri BaseAddress)
{
    public async Task<IEnumerable<Todo>> ListTodosAsync()
    {
        using var httpClient = new HttpClient();
        httpClient.BaseAddress = BaseAddress;
        
        var response = await httpClient.GetAsync("todos");
        var items = await response
            .Content
            .ReadFromJsonAsync<IEnumerable<Todo>>();

        return items ?? [];
    }

    public async Task<TodoItem?> CreateTodoAsync(
        string description,
        int? priority = 0)
    {
        using var httpClient = new HttpClient();
        httpClient.BaseAddress = BaseAddress;

        var response = await httpClient.PostAsJsonAsync(
            "todos", new
            {
                description, 
                priority,
            });
        
        var item = await response
            .Content
            .ReadFromJsonAsync<TodoItem>();

        return item;
    }
}