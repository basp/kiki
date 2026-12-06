namespace Kiki.Clients;

using System.Text.Json;
using Common;
using Common.Json;
using Domain;
using Models;

public class KikiClient(Uri baseAddress)
{
    public static JsonSerializerOptions JsonSerializerOptions { get; set; } =
        KikiJsonSerializerOptions.Create();
    
    internal static readonly HttpClient Http = new();
    
    public TodoClient Todos { get; } = new(baseAddress);
}