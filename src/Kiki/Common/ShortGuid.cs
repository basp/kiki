namespace Kiki.Common;

using System.Buffers.Text;
using System.Diagnostics.CodeAnalysis;

public readonly record struct ShortGuid(Guid Value) : IParsable<ShortGuid>
{
    public static ShortGuid New() => new(Guid.CreateVersion7());
    
    public static ShortGuid Parse(string s, IFormatProvider? provider)
    {
        Span<byte> bytes = stackalloc byte[16];
        if (!Base64Url.TryDecodeFromChars(s, bytes, out var written) ||
            written != 16)
        {
            throw new FormatException();
        }
        
        // Encoding with bigEndian: true preserves the chronological
        // lexicographical sorting of UUIDv7 even in its encoded string form.
        return new ShortGuid(new Guid(bytes, bigEndian: true));
    }

    public static bool TryParse(
        [NotNullWhen(true)] string? s, 
        IFormatProvider? provider, 
        out ShortGuid result)
    {
        result = default;

        if (string.IsNullOrWhiteSpace(s) ||
            s.Length != 22)
        {
            return false;
        }
        
        Span<byte> bytes = stackalloc byte[16];
        if (!Base64Url.TryDecodeFromChars(s, bytes, out var written) ||
            written != 16)
        {
            return false;
        }

        result = new ShortGuid(new Guid(bytes, bigEndian: true));
        return true;
    }

    public override string ToString()
    {
        Span<byte> bytes = stackalloc byte[16];
        this.Value.TryWriteBytes(bytes, bigEndian: true, out _);
        return Base64Url.EncodeToString(bytes);
    }
}