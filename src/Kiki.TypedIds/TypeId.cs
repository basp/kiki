namespace Kiki.TypedIds;

using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

public readonly struct TypeId(string prefix, Guid uuid) :
    ITypeId,
    IEquatable<TypeId>,
    ISpanParsable<TypeId>,
    IUtf8SpanParsable<TypeId>,
    ISpanFormattable,
    IComparable<TypeId>,
    IComparable
{
    #region Factory methods
    
    public static TypeId<T> New<T>() => new(Guid.CreateVersion7());
    
    public static TypeId<T> Parse<T>(string s) =>
        TypeId<T>.Parse(s, CultureInfo.InvariantCulture);
    
    public static bool TryParse<T>(string s, out TypeId<T> result) =>
        TypeId<T>.TryParse(s, CultureInfo.InvariantCulture, out result);
    
    public static TypeId<T> Parse<T>(ReadOnlySpan<char> s) =>
        TypeId<T>.Parse(s, CultureInfo.InvariantCulture);
    
    public static bool TryParse<T>(
        ReadOnlySpan<char> s, 
        out TypeId<T> result) =>
        TypeId<T>.TryParse(s, CultureInfo.InvariantCulture, out result);

    public static TypeId<T> Parse<T>(ReadOnlySpan<byte> utf8text) =>
        TypeId<T>.Parse(utf8text, CultureInfo.InvariantCulture);
    
    public static bool TryParse<T>(
        ReadOnlySpan<byte> utf8text,
        out TypeId<T> result) =>
        TypeId<T>.TryParse(utf8text, CultureInfo.InvariantCulture, out result);
     
    public static bool TryParse(string? s, out TypeId result) =>
        TryParse(s.AsSpan(), CultureInfo.InvariantCulture, out result);

    public static bool TryParse(ReadOnlySpan<char> s, out TypeId result) =>
        TryParse(s, CultureInfo.InvariantCulture, out result);
    
    public static bool TryParse(ReadOnlySpan<byte> s, out TypeId result) =>
        TryParse(s, CultureInfo.InvariantCulture, out result);
   
    #endregion
    
    #region ITypeId

    public string Prefix => prefix ?? string.Empty;

    public Guid Uuid => uuid;

    public int Length =>
        (this.Prefix.Length > 0 ? this.Prefix.Length + 1 : 0) +
        TypeIdConstants.IdLength;
    
    public int CopyTo(Span<char> buffer)
    {
        var normalizedPrefix = this.Prefix;
        var prefixLength = normalizedPrefix.Length;
        var written = 0;
        if (prefixLength > 0)
        {
            normalizedPrefix.CopyTo(buffer);
            buffer[prefixLength] = '_';
            written += prefixLength + 1;
        }
        
        written += Base32.Encode(uuid, buffer[written..]);
        return written;
    }

    public string GetSuffix()
    {
        Span<char> chars = stackalloc char[TypeIdConstants.IdLength];
        Base32.Encode(uuid, chars);
        return new string(chars);
    }

    public int GetSuffix(Span<char> buffer) =>
        Base32.Encode(uuid, buffer);
    
    public override string ToString()
    {
        var normalizedPrefix = this.Prefix;
        var prefixLength = normalizedPrefix.Length;
        var written = 0;
        Span<char> chars = stackalloc char[this.Length];
        if (prefixLength > 0)
        {
            normalizedPrefix.CopyTo(chars);
            chars[prefixLength] = '_';
            written += prefixLength + 1;
        }

        written += Base32.Encode(uuid, chars[written..]);
        Debug.Assert(written == chars.Length);
        return new string(chars);
    }

    #endregion

    #region IEquatable<TypeId>

    public bool Equals(TypeId other) =>
        this.Prefix == other.Prefix && uuid == other.Uuid;

    #endregion

    #region IComparable<TypeId>

    public int CompareTo(TypeId other) =>
        TypeIdComparer.Default.Compare(this, other);
    
    #endregion

    #region IComparable

    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not TypeId other)
        {
            throw new ArgumentException(
                $"Object mest be of type {nameof(TypeId)}");
        }
        
        return this.CompareTo(other);
    }
    
    #endregion
    
    #region ISpanFormattable
    
    public string ToString(string? format, IFormatProvider? formatProvider) =>
        this.ToString();

    public bool TryFormat(
        Span<char> destination, 
        out int charsWritten, 
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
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

    public static TypeId Parse(string s, IFormatProvider? provider) =>
        TryParse(s.AsSpan(), provider, out var result)
            ? result
            : ThrowTypeIdFormatException(s);
    
    public static bool TryParse(
        [NotNullWhen(true)] string? s, 
        IFormatProvider? provider, 
        out TypeId result) =>
        TryParse(s.AsSpan(), provider, out result);

    public static TypeId Parse(
        ReadOnlySpan<char> s, 
        IFormatProvider? provider = null) =>
        TryParse(s, provider, out var result)
            ? result
            : ThrowTypeIdFormatException(s.ToString());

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
            if (!Base32.TryDecode(base32, out var uuid))
            {
                result = default;
                return false;
            }
            
            result = new TypeId(prefix.ToString(), uuid);
        }
        else
        {
            if (!Base32.TryDecode(s, out var uuid))
            {
                result = default;
                return false;
            }

            result = new TypeId(string.Empty, uuid);
        }

        return true;
    }
    
    #endregion

    #region IUtf8SpanParsable<TypeId>
    
    public static TypeId Parse(
        ReadOnlySpan<byte> utf8Text, 
        IFormatProvider? provider) =>
        TryParse(utf8Text, provider, out var result) 
            ? result 
            : ThrowTypeIdFormatException(Encoding.UTF8.GetString(utf8Text));
    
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
        
        Span<char> buffer = stackalloc char[charCount];
        Encoding.UTF8.GetChars(utf8Text, buffer);
        return TryParse(buffer, provider, out result);
    }
    
    #endregion
    
    #region Operators
    
    public static bool operator ==(in TypeId left, in TypeId right) =>
        left.Equals(right);
    
    public static bool operator !=(in TypeId left, in TypeId right) =>
        !left.Equals(right);
    
    public static bool operator <(in TypeId left, in TypeId right) =>
        left.CompareTo(right) < 0;
    
    public static bool operator >(in TypeId left, in TypeId right) =>
        left.CompareTo(right) > 0;

    public static bool operator <=(in TypeId left, in TypeId right) =>
        left.CompareTo(right) <= 0;
    
    public static bool operator >=(in TypeId left, in TypeId right) =>
        left.CompareTo(right) >= 0;
    
    #endregion
    
    public override bool Equals([NotNullWhen(true)] object? obj) =>
        obj is TypeId other && this.Equals(other);

    public override int GetHashCode() => HashCode.Combine(this.Prefix, uuid);
    
    private static TypeId ThrowTypeIdFormatException(string s) =>
        throw new FormatException($"Invalid TypeId format: '{s}'");
    
    private static class Parser
    {
        private static readonly SearchValues<char> Alphabet =
            SearchValues.Create("_abcdefghijklmnopqrstuvwxyz0123456789");

        public static bool IsValidPrefix(ReadOnlySpan<char> s)
        {
            if (s.Length == 0)
            {
                return true;
            }

            if (s.Length > TypeIdConstants.MaxPrefixLength)
            {
                return false;
            }

            if (s[0] == '_')
            {
                return false;
            }

            if (s[^1] == '_')
            {
                return false;
            }

            return !s.ContainsAnyExcept(Alphabet);
        }
    }
}