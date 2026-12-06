namespace Kiki.Clients;

using System.Text.Json;
using Common;
using Common.Json;
using Domain;
using Models;

public class KikiClient(Uri BaseAddress)
{
    private static JsonSerializerOptions JsonSerializerOptions { get; set; } =
        KikiJsonSerializerOptions.Create();
    
    private static readonly HttpClient httpClient = new();
    
    public async Task<IEnumerable<TodoItem>> ListTodosAsync(
        CancellationToken ct = default)
    {
        httpClient.BaseAddress = BaseAddress;
        
        var response = await httpClient.GetAsync("todos", ct);
        var items = await response
            .Content
            .ReadFromJsonAsync<IEnumerable<TodoItem>>(
                KikiClient.JsonSerializerOptions, 
                ct);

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
            .ReadFromJsonAsync<TodoItem>(
                KikiClient.JsonSerializerOptions,
                ct);

        return item;
    }

    public async Task DeleteTodoAsync(
        TypeId<Todo> id,
        CancellationToken ct = default)
    {
        httpClient.BaseAddress = BaseAddress;
        
        var response = await httpClient.DeleteAsync(
            $"todos/{id}", 
            ct);
        
        response.EnsureSuccessStatusCode();
    }
}