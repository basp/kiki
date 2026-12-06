namespace Kiki.TypeId;

public interface ITypeId
{
    string Prefix { get; }

    int Length { get; }

    int CopyTo(Span<char> buffer);

    string GetSuffix();

    int GetSuffix(Span<char> buffer);

    string ToString();
}