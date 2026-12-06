namespace Kiki.Common.Json;

using System.Text.Json;
using System.Text.Json.Serialization;

public static class Extensions
{
    public static JsonSerializerOptions UseKiki(this JsonSerializerOptions options)
    {
        options
            .Converters
            .Add(new TypeIdJsonConverter());
        
        options
            .PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        
        options.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;

        return options;
    }
}