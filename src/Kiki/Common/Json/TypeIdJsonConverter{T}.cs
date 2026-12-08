namespace Kiki.Common.Json;

using System.Text.Json;
using System.Text.Json.Serialization;
using TypedIds;

public class TypeIdJsonConverter<TId> :
    JsonConverter<TId>
    where TId : struct, ITypeId, IUtf8SpanParsable<TId>
{
    public override TId Read(
        ref Utf8JsonReader reader, 
        Type typeToConvert, 
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException(
                $"Unexpected toking parsing {typeof(TId).Name}. " +
                $"Expected String, got {reader.TokenType}.");
        }

        var valueSpan = reader.ValueSpan;
        if (!TId.TryParse(valueSpan, null, out var typeId))
        {
            throw new JsonException(
                $"Invalid {typeof(TId).Name} format: {reader.GetString()}.");
        }

        return typeId;
    }

    public override void Write(
        Utf8JsonWriter writer, 
        TId value, 
        JsonSerializerOptions options)
    {
        Span<char> buffer = stackalloc char[TypeIdConstants.MaxLength];
        var length = value.CopyTo(buffer);
        writer.WriteStringValue(buffer[..length]);
    }

    public override TId ReadAsPropertyName(
        ref Utf8JsonReader reader, 
        Type typeToConvert, 
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.PropertyName)
        {
            throw new JsonException(
                $"Unexpected toking parsing {typeof(TId).Name}. " +
                $"Expected PropertyName, got {reader.TokenType}.");
        }

        var valueSpan = reader.ValueSpan;
        if (!TId.TryParse(valueSpan, null, out var typeId))
        {
            throw new JsonException(
                $"Invalid {typeof(TId).Name} format: {reader.GetString()}.");
        }

        return typeId;
    }

    public override void WriteAsPropertyName(
        Utf8JsonWriter writer, 
        TId value, 
        JsonSerializerOptions options)
    {
        Span<char> buffer = stackalloc char[TypeIdConstants.MaxLength];
        var length = value.CopyTo(buffer);
        writer.WritePropertyName(buffer[..length]);
    }
}