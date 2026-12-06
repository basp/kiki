namespace Kiki.Common;

[AttributeUsage(
    AttributeTargets.Class | AttributeTargets.Struct,
    Inherited = false)]
public sealed class TypeIdAttribute : Attribute
{
    public string? Prefix { get; }
    
    public TypeIdAttribute(string? prefix = null)
    {
        this.Prefix = prefix;
    }
}