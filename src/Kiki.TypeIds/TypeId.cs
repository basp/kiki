namespace Kiki.TypedIds;

public readonly struct TypeId :
    ITypeId
{
    public string Prefix { get; }
    public Guid Uuid { get; }
    public int Length { get; }
    public int CopyTo(Span<char> buffer)
    {
        throw new NotImplementedException();
    }

    public string GetSuffix()
    {
        throw new NotImplementedException();
    }

    public int GetSuffix(Span<char> buffer)
    {
        throw new NotImplementedException();
    }
}