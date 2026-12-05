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
        if (reader.TokenType != JsonTokenType.String
            || !Kid.TryParse(reader.GetString(), provider: null, out var kid))
        {
            throw new JsonException("The JSON value is not a valid base-62 Kid.");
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