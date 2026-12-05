namespace Kiki.Common;

using Microsoft.AspNetCore.Http.Json;

public static class KidExtensions
{
    public static void UseKindIds(this JsonOptions options)
    {
        options
            .SerializerOptions
            .Converters
            .Add(new Kid2JsonConverter());
    }
}