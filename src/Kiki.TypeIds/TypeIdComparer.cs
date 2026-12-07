namespace Kiki.TypedIds;

internal static class TypeIdComparer
{
    public static IComparer<TypeId> Lex => LexComparer.Instance;
    
    public static IComparer<TypeId> Timestamp => TimestampComparer.Instance;
    
    public static IComparer<TypeId> Default { get; set; } = Lex;
}

internal class LexComparer : IComparer<TypeId>
{
    public static LexComparer Instance { get; } = new();

    public int Compare(TypeId x, TypeId y)
    {
        var prefixComparison = string.Compare(
            x.Prefix, 
            y.Prefix, 
            StringComparison.Ordinal);
        
        return prefixComparison != 0 
            ? prefixComparison 
            : x.Uuid.CompareTo(y.Uuid);
    }
}

internal class TimestampComparer : IComparer<TypeId>
{
    public static TimestampComparer Instance { get; } = new();
    
    public int Compare(TypeId x, TypeId y)
    {
        var uuidComparison = x.Uuid.CompareTo(y.Uuid);
        if (uuidComparison != 0)
        {
            return uuidComparison;
        }
        
        return string.Compare(
            x.Prefix, 
            y.Prefix, 
            StringComparison.Ordinal);
    }
}