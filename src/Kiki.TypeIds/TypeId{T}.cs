namespace Kiki.TypedIds;

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;

public readonly struct TypeId<T>(Guid uuid) :
    ITypeId,
    IEquatable<TypeId<T>>,
    ISpanParsable<TypeId<T>>,
    IUtf8SpanParsable<TypeId<T>>,
    ISpanFormattable,
    IComparable<TypeId<T>>,
    IComparable
{
    public static string Prefix { get; } = TypeId<T>.GetPrefix();

    public static int Length { get; } =
        (TypeId<T>.Prefix.Length > 0 ? TypeId<T>.Prefix.Length + 1 : 0) +
        TypeIdConstants.IdLength;

    #region ITypeId
    
    public Guid Uuid => uuid;
    
    string ITypeId.Prefix => TypeId<T>.Prefix;
    
    int ITypeId.Length => TypeId<T>.Length;
    
    public int CopyTo(Span<char> buffer)
    {
        var prefixLength = TypeId<T>.Prefix.Length;
        var written = 0;
        if (prefixLength > 0)
        {
            TypeId<T>.Prefix.CopyTo(buffer);
            buffer[prefixLength] = '_';
            written += prefixLength + 1;
        }
        
        written += Base32.Encode(uuid, buffer[written..]);
        return written;
    }

    public string GetSuffix()
    {
        Span<char> buffer = stackalloc char[TypeIdConstants.IdLength];
        Base32.Encode(uuid, buffer);
        return new string(buffer);
    }

    public int GetSuffix(Span<char> buffer) => Base32.Encode(uuid, buffer);

    public override string ToString()
    {
        var prefixLength = TypeId<T>.Prefix.Length;
        var written = 0;
        Span<char> buffer = stackalloc char[TypeId<T>.Length];
        if (prefixLength > 0)
        {
            TypeId<T>.Prefix.CopyTo(buffer);
            buffer[prefixLength] = '_';
            written += prefixLength + 1;
        }
        written += Base32.Encode(uuid, buffer[written..]);
        Debug.Assert(written == buffer.Length);
        return new string(buffer);
    }

    #endregion

    #region IEquatable<TypeId<T>>
    
    public bool Equals(TypeId<T> other) => uuid.Equals(other.Uuid);
    
    #endregion
    
    #region ISpanParsable<TypeId<T>>
    
    public static TypeId<T> Parse(
        string s, 
        IFormatProvider? provider) =>
        TryParse(s.AsSpan(), provider, out var result) 
            ? result 
            : throw new FormatException();

    public static bool TryParse(
        [NotNullWhen(true)] string? s, 
        IFormatProvider? provider, 
        out TypeId<T> result) =>
        TryParse(s.AsSpan(), provider, out result);

    public static TypeId<T> Parse(
        ReadOnlySpan<char> s, 
        IFormatProvider? provider) =>
        TryParse(s, provider, out var result) 
            ? result 
            : throw new FormatException();

    public static bool TryParse(
        ReadOnlySpan<char> s, 
        IFormatProvider? provider, 
        out TypeId<T> result)
    {
        if (s.Length == Length)
        {
            if (Prefix.Length > 0)
            {
                if(
                    s[..Prefix.Length].SequenceEqual(Prefix) &&
                    s[Prefix.Length] == '_' &&
                    Base32.TryDecode(
                        s[(Prefix.Length + 1)..], 
                        out var uuid))
                {
                    result = new TypeId<T>(uuid);
                    return true;
                }
            }
            else
            {
                if (Base32.TryDecode(s, out var uuid))
                {
                    result = new TypeId<T>(uuid);
                    return true;
                }
            }
        }

        result = default;
        return false;
    }
    
    #endregion

    #region IUtf8SpanParsable<TypeId<T>>
    
    public static TypeId<T> Parse(
        ReadOnlySpan<byte> utf8Text, 
        IFormatProvider? provider) =>
        TryParse(utf8Text, provider, out var result) 
            ? result 
            : throw new FormatException();

    public static bool TryParse(
        ReadOnlySpan<byte> utf8Text, 
        IFormatProvider? provider, 
        out TypeId<T> result)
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
    
    #region ISpanFormattable
    
    public string ToString(
        string? format, 
        IFormatProvider? formatProvider)
    {
        var prefixLength = Prefix.Length;
        var written = 0;
        Span<char> buffer = stackalloc char[Length];
        if (prefixLength > 0)
        {
            Prefix.CopyTo(buffer);
            buffer[prefixLength] = '_';
            written = prefixLength + 1;
        }
        
        written += Base32.Encode(uuid, buffer[written..]);
        Debug.Assert(written == buffer.Length);
        return new string(buffer);
    }

    public bool TryFormat(
        Span<char> destination, 
        out int charsWritten, 
        ReadOnlySpan<char> format, 
        IFormatProvider? provider)
    {
        if (destination.Length < Length)
        {
            charsWritten = 0;
            return false;
        }
        
        charsWritten = this.CopyTo(destination);
        return true;
    }

    #endregion

    #region IComparable<TypeId<T>>
    
    public int CompareTo(TypeId<T> other) =>
        TypeIdComparer.Default.Compare(this, other);

    #endregion

    #region IComparable

    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not TypeId<T> other)
        {
            throw new ArgumentException(
                $"Object must be of type {typeof(TypeId<T>).Name}");
        }
        
        return this.CompareTo(other);
    }
    
    #endregion
    
    public override bool Equals([NotNullWhen(true)] object? obj) =>
        (obj is TypeId<T> typed && this.Equals(typed)) ||
        (obj is TypeId untyped && 
         Prefix.Equals(untyped.Prefix) && 
         this.Uuid.Equals(untyped.Uuid));

    public override int GetHashCode() =>
        HashCode.Combine(Prefix, this.Uuid);

    public static implicit operator TypeId(TypeId<T> typed) =>
        new(Prefix, typed.Uuid);
    
    public static bool operator ==(TypeId<T> left, TypeId<T> right) =>
        left.Equals(right);
    
    public static bool operator !=(TypeId<T> left, TypeId<T> right) =>
        !left.Equals(right);

    public static bool operator <(TypeId<T> left, TypeId<T> right) =>
        left.CompareTo(right) < 0;
    
    public static bool operator >(TypeId<T> left, TypeId<T> right) =>
        left.CompareTo(right) > 0;
    
    public static bool operator <=(TypeId<T> left, TypeId<T> right) =>
        left.CompareTo(right) <= 0;
    
    public static bool operator >=(TypeId<T> left, TypeId<T> right) =>
        left.CompareTo(right) >= 0;

    public static bool TryParse(
        string s, 
        out TypeId<T> result) =>
        TryParse(s, CultureInfo.InvariantCulture, out result);
    
    public static bool TryParse(
        ReadOnlySpan<char> s, 
        out TypeId<T> result) =>
        TryParse(s, CultureInfo.InvariantCulture, out result);
    
    public static bool TryParse(
        ReadOnlySpan<byte> utf8test, 
        out TypeId<T> result) =>
        TryParse(utf8test, CultureInfo.InvariantCulture, out result);
    
    private static string GetPrefix() =>
        JsonNamingPolicy
            .SnakeCaseLower
            .ConvertName(typeof(T).Name);
}