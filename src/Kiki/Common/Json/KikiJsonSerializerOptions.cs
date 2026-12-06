namespace Kiki.Common.Json;

using System.Text.Json;

public static class KikiJsonSerializerOptions
{
    public static JsonSerializerOptions Create(
        bool writeIndented = false)
    {
        var opts = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = writeIndented,
        };

        return opts.UseKiki();
    }
}