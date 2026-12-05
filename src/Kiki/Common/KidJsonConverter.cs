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
        return new Kid(reader.GetGuid());
    }

    public override void Write(
        Utf8JsonWriter writer,
        Kid value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}