namespace Kiki.Common.Json;

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using TypedIds;

public class TypeIdJsonConverter : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert == typeof(TypeId) || (
            RuntimeFeature.IsDynamicCodeSupported &&
            typeToConvert.IsGenericType &&
            typeToConvert.GetGenericTypeDefinition() == typeof(TypeId<>));

    public override JsonConverter? CreateConverter(
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (typeToConvert == typeof(TypeId))
        {
            return new InternalTypeIdJsonConverter();
        }
        
        if (!RuntimeFeature.IsDynamicCodeSupported)
        {
            return null;
        }
        
        var converterType = typeof(TypeIdJsonConverter<>)
            .MakeGenericType(typeToConvert);
        return (JsonConverter?)Activator
            .CreateInstance(converterType);
    }

    private class InternalTypeIdJsonConverter : JsonConverter<TypeId>
    {
        public override TypeId Read(
            ref Utf8JsonReader reader, 
            Type typeToConvert, 
            JsonSerializerOptions options) =>
            InternalTypeIdJsonConverter.ReadTypeId(ref reader);

        public override void Write(
            Utf8JsonWriter writer, 
            TypeId value, 
            JsonSerializerOptions options)
        {
            Span<char> buffer = stackalloc char[TypeIdConstants.MaxLength];
            var length = value.CopyTo(buffer);
            writer.WriteStringValue(buffer[..length]);
        }

        public override TypeId ReadAsPropertyName(
            ref Utf8JsonReader reader, 
            Type typeToConvert, 
            JsonSerializerOptions options) =>
            InternalTypeIdJsonConverter.ReadTypeId(ref reader);

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer, 
            TypeId value, 
            JsonSerializerOptions options)
        {
            Span<char> buffer = stackalloc char[TypeIdConstants.MaxLength];
            var length = value.CopyTo(buffer);
            writer.WritePropertyName(buffer[..length]);
        }

        private static TypeId ReadTypeId(ref Utf8JsonReader reader)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException(
                    $"Unexpected token parsing TypeId. " +
                    $"Expected String, got: {reader.TokenType}.");
            }

            var valueSpan = reader.ValueSpan;
            // ReSharper disable once InvocationIsCultureSensitive
            if (!TypeId.TryParse(valueSpan, null, out var typeId))
            {
                throw new JsonException(
                    $"Invalid TypeId format: {reader.GetString()} ");
            }

            return typeId;
        }
    }
}