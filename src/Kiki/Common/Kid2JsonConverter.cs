namespace Kiki.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

public class Kid2JsonConverter : JsonConverter<Kid2>
{
    public override Kid2 Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        return new Kid2(reader.GetGuid());
    }

    public override void Write(
        Utf8JsonWriter writer,
        Kid2 value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}