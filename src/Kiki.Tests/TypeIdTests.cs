namespace Kiki.Tests;

using System.Globalization;
using TypedIds;

public class TypeIdTests
{
    [Fact]
    public void BasicRoundTrip()
    {
        var uuid = Guid.CreateVersion7();
        var typed = new TypeId<int>(uuid);
        var parsed = TypeId.Parse<int>(typed.ToString());
        Assert.Equal(typed, parsed);
        Assert.Equal("int32", ((ITypeId)parsed).Prefix);
        Assert.Equal(typed.Uuid, parsed.Uuid);
    }
}
