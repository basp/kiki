namespace Kiki.Clients;

using System.Text.Json;
using Common.Json;

public class KikiClient(Uri baseAddress) : IKikiClient
{
    public static JsonSerializerOptions JsonSerializerOptions { get; set; } =
        KikiJsonSerializerOptions.Create();
    
    internal static readonly HttpClient Http = new();
    
    public ITodoClient Todos { get; } = new TodoClient(baseAddress);
}