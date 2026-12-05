namespace Kiki.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

public class KidJsonConverter : JsonConverter<Kid>
{
    public override Kid Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var s = reader.GetString();
        if (reader.TokenType != JsonTokenType.String || 
            !Kid.TryParse(s, provider: null, out var kid))
        {
            throw new JsonException("invalid_kid.");
        }

        return kid;
    }

    public override void Write(
        Utf8JsonWriter writer,
        Kid value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}