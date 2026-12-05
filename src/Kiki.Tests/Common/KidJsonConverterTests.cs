namespace Kiki.Tests.Common;

using System.Text.Json;
using Kiki.Common;
using Xunit;

public class KidJsonConverterTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Converters = { new KidJsonConverter() }
    };

    [Fact]
    public void Read_ParsesKnownBase62Value()
    {
        var kid = JsonSerializer.Deserialize<Kid>("\"02p5oQZoHTv0zeY5yG21K3\"", JsonOptions);

        Assert.Equal(new Guid("017F22E2-79B0-7CC3-98C4-DC0C0C07398F"), kid.Value);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF")]
    [InlineData("017F22E2-79B0-7CC3-98C4-DC0C0C07398F")]
    public void Read_RoundTripsBase62Value(string guidText)
    {
        var kid = new Kid(Guid.Parse(guidText));

        var json = JsonSerializer.Serialize(kid, JsonOptions);
        var deserialized = JsonSerializer.Deserialize<Kid>(json, JsonOptions);

        Assert.Equal(kid, deserialized);
    }

    [Theory]
    [InlineData("\"short\"")]
    [InlineData("\"000000000000000000000!\"")]
    [InlineData("\"zzzzzzzzzzzzzzzzzzzzzz\"")]
    [InlineData("\"017F22E2-79B0-7CC3-98C4-DC0C0C07398F\"")]
    [InlineData("null")]
    [InlineData("123")]
    [InlineData("true")]
    [InlineData("{}")]
    [InlineData("[]")]
    public void Read_RejectsInvalidJsonValues(string json)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Kid>(json, JsonOptions));
    }
}