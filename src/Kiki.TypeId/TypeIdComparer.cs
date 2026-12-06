using Kiki.TypeId;

namespace Kiki.TypeId;

public static class TypeIdComparer
{
    public static IComparer<TypeId> Lex => 
        TypeIdLexComparer.Instance;

    public static IComparer<TypeId> Timestamp => 
        TypeIdTimestampComparer.Instance;

    public static IComparer<TypeId> Default { get; set; } = Lex;
}

internal class TypeIdLexComparer : IComparer<TypeId>
{
    public static TypeIdLexComparer Instance { get; } = new();

    public int Compare(TypeId x, TypeId y)
    {
        var prefixComparison = string.CompareOrdinal(
            x.Prefix, 
            y.Prefix);
        
        return prefixComparison != 0 
            ? prefixComparison 
            : UuidComparer.Instance.Compare(x.Uuid, y.Uuid);
    }
}

internal class TypeIdTimestampComparer : IComparer<TypeId>
{
    public static TypeIdTimestampComparer Instance { get; } = new();

    public int Compare(TypeId x, TypeId y)
    {
        var uuidComparison = UuidComparer
            .Instance
            .Compare(x.Uuid, y.Uuid);
        
        return uuidComparison != 0 
            ? uuidComparison 
            : string.CompareOrdinal(x.Prefix, y.Prefix);
    }
}