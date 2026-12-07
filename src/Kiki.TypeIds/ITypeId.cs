namespace Kiki.TypedIds;

public interface ITypeId
{
    string Prefix { get; }
    
    Guid Uuid { get; }

    int Length { get; }

    int CopyTo(Span<char> buffer);

    string GetSuffix();

    int GetSuffix(Span<char> buffer);

    string ToString();
}
