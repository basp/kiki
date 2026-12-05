namespace Kiki.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

public class ShortGuidJsonConverter : JsonConverter<ShortGuid>
{
    public override ShortGuid Read(
        ref Utf8JsonReader reader, 
        Type typeToConvert, 
        JsonSerializerOptions options)
    {
        return new ShortGuid(reader.GetGuid());
    }

    public override void Write(
        Utf8JsonWriter writer, 
        ShortGuid value, 
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}