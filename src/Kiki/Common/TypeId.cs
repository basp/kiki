namespace Kiki.Common;

using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;

public readonly record struct TypeId(string Prefix, Guid Uuid) :
    ITypeId,
    ISpanParsable<TypeId>,
    IUtf8SpanParsable<TypeId>,
    ISpanFormattable,
    IComparable<TypeId>,
    IComparable
{
    public static TypeId New() =>
        new(string.Empty, Guid.CreateVersion7());

    public static TypeId<T> New<T>() => new(Guid.CreateVersion7());
    
    public static TypeId New(string prefix) => 
        TypeId.New(prefix, Guid.CreateVersion7());

    public static TypeId New(string prefix, Guid uuid)
    {
        if (!Parser.IsValidPrefix(prefix))
        {
            ThrowPrefixFormatException(prefix);
            
            static void ThrowPrefixFormatException(string prefix) =>
                throw new FormatException($"Invalid TypeId prefix '{prefix}'");
        }
        
        return new TypeId(prefix, uuid);
    }

    public int Length =>
        (this.Prefix.Length > 0 
            ? this.Prefix.Length + 1 
            : 0) + 
        TypeIdConstants.IdLength;

    public const int MaxLength = TypeIdConstants.MaxLength;
    
    public int CopyTo(Span<char> buffer)
    {
        var prefix = this.Prefix;
        var prefixLength = prefix.Length;
        var written = 0;
        if (prefixLength > 0)
        {
            prefix.CopyTo(buffer);
            buffer[prefixLength] = '_';
            written += prefixLength + 1;
        }

        written += UuidBase32.Encode(this.Uuid, buffer[written..]);
        return written;
    }

    public string GetSuffix()
    {
        Span<char> chars = stackalloc char[TypeIdConstants.IdLength];
        UuidBase32.Encode(this.Uuid, chars);
        return new string(chars);
    }

    public int GetSuffix(Span<char> buffer) =>
        UuidBase32.Encode(this.Uuid, buffer);
    
    public override string ToString()
    {
        var prefix = this.Prefix;
        var prefixLength = prefix.Length;
        var written = 0;
        Span<char> chars = stackalloc char[this.Length];
        if (prefixLength > 0)
        {
            prefix.CopyTo(chars);
            chars[prefixLength] = '_';
            written += prefixLength + 1;
        }
        
        written += UuidBase32.Encode(this.Uuid, chars[written..]);
        Debug.Assert(written == chars.Length);
        return new string(chars);
    }

    #region IComparable
    
    public int CompareTo(object? obj)
    {
        return obj switch
        {
            null => 1,
            TypeId other => this.CompareTo(other),
            _ => throw new ArgumentException(
                    $"Object must be of type {nameof(TypeId)}", 
                    nameof(obj))
        };
    }
    
    #endregion

    #region IComparable<TypeId>
    
    public int CompareTo(TypeId other) =>
        TypeIdComparer.Default.Compare(this, other);
    
    #endregion

    #region ISpanFormattable
    
    public string ToString(
        string? format, 
        IFormatProvider? formatProvider = null) =>
        this.ToString();

    public bool TryFormat(
        Span<char> destination, 
        out int charsWritten, 
        ReadOnlySpan<char> format, 
        IFormatProvider? provider = null)
    {
        if (destination.Length < this.Length)
        {
            charsWritten = 0;
            return false;
        }

        charsWritten = this.CopyTo(destination);
        return true;
    }
    
    #endregion

    #region ISpanParsable<TypeId>
    
    public static TypeId Parse(
        string s,
        IFormatProvider? provider = null) =>
        TypeId.TryParse(s.AsSpan(), provider, out var result) 
            ? result 
            : TypeId.ThrowTypeIdFormatException(s);

    public static bool TryParse(
        [NotNullWhen(true)] string? s,
        IFormatProvider? provider,
        out TypeId result) =>
        TypeId.TryParse(s.AsSpan(), provider, out result);

    public static TypeId Parse(
        ReadOnlySpan<char> s, 
        IFormatProvider? provider = null) =>
        TypeId.TryParse(s, provider, out var result) 
            ? result 
            : TypeId.ThrowTypeIdFormatException(s.ToString());

    public static bool TryParse(
        ReadOnlySpan<char> s, 
        IFormatProvider? provider, 
        out TypeId result)
    {
        if (s.Length < TypeIdConstants.IdLength)
        {
            result = default;
            return false;
        }
        
        if (s.Length > TypeIdConstants.MaxLength)
        {
            result = default;
            return false;
        }
        
        if (s.Length > TypeIdConstants.IdLength)
        {
            var separatorIndex = s.Length - TypeIdConstants.IdLength - 1;
            if (s[separatorIndex] != '_')
            {
                result = default;
                return false;
            }
            
            var prefix = s[..separatorIndex];
            if (!Parser.IsValidPrefix(prefix))
            {
                result = default;
                return false;
            }

            var base32 = s[(separatorIndex + 1)..];
            if (!UuidBase32.TryDecode(base32, out var uuid))
            {
                result = default;
                return false;
            }
            
            result = new TypeId(prefix.ToString(), uuid);
        }
        else
        {
            if (!UuidBase32.TryDecode(s, out var uuid))
            {
                result = default;
                return false;
            }
            
            result = new TypeId(string.Empty, uuid);
        }

        return true;
    }
    
    #endregion

    # region IUtf8SpanParsable<TypeId>
    
    public static TypeId Parse(
        ReadOnlySpan<byte> utf8Text, 
        IFormatProvider? provider = null) =>
        TypeId.TryParse(utf8Text, provider, out var result)
            ? result
            : TypeId.ThrowTypeIdFormatException(utf8Text.ToString());

    public static bool TryParse(
        ReadOnlySpan<byte> utf8Text, 
        IFormatProvider? provider, 
        out TypeId result)
    {
        var charCount = Encoding.UTF8.GetCharCount(utf8Text);
        if (charCount != utf8Text.Length || 
            charCount > TypeIdConstants.MaxLength)
        {
            result = default;
            return false;
        }

        Span<char> charBuffer = stackalloc char[charCount];
        Encoding.UTF8.GetChars(utf8Text, charBuffer);
        return TypeId.TryParse(charBuffer, provider, out result);
    }
    
    # endregion
    
    public static TypeId<T> Parse<T>(
        string s,
        IFormatProvider? provider = null) => TypeId<T>.Parse(s, provider);
    
    public static bool TryParse(
        ReadOnlySpan<byte> utf8Text, 
        out TypeId result) =>
        // ReSharper disable once InvocationIsCultureSensitive
        TypeId.TryParse(utf8Text, null, out result);
    
    private static TypeId ThrowTypeIdFormatException(string s) =>
        throw new FormatException($"Invalid TypeId format: '{s}'");
    
    internal static class Parser
    {
        private static readonly SearchValues<char> Alphabet =
            // ReSharper disable once StringLiteralTypo
            SearchValues.Create("_abcdefghijklmnopqrstuvwxyz");

        public static bool IsValidPrefix(ReadOnlySpan<char> prefix)
        {
            if (prefix.Length == 0)
            {
                return true;
            }

            if (prefix.Length > TypeIdConstants.MaxPrefixLength)
            {
                return false;
            }

            if (prefix[0] == '_')
            {
                return false;
            }

            if (prefix[^1] == '_')
            {
                return false;
            }
            
            return !prefix.ContainsAnyExcept(Parser.Alphabet);
        }
    }
}