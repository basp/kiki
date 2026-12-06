namespace Kiki.TypeId;

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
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
    private static readonly string prefix = 
        TypeId<T>.GetPrefixFromAttribute();

    private static readonly int length =
        (TypeId<T>.prefix.Length > 0
            ? TypeId<T>.prefix.Length + 1
            : 0) +
        TypeIdConstants.IdLength;

    public static string Prefix => TypeId<T>.prefix;

    public Guid Uuid => uuid;
    
    public static TypeId<T> New() => new(Guid.CreateVersion7());
    
    public static TypeId<T> New(Guid uuid) => new(uuid);
    
    #region ITypeId    
    
    string ITypeId.Prefix => TypeId<T>.prefix;

    public int Length => TypeId<T>.length;
 
    public int CopyTo(Span<char> buffer)
    {
        var prefixLength = TypeId<T>.prefix.Length;
        var written = 0;
        if (TypeId<T>.length > 0)
        {
            TypeId<T>.prefix.CopyTo(buffer);
            buffer[prefixLength] = '_';
            written += prefixLength + 1;
        }

        written += UuidBase32.Encode(uuid, buffer[written..]);
        return written;
    }

    public string GetSuffix()
    {
        Span<char> chars = stackalloc char[TypeIdConstants.IdLength];
        UuidBase32.Encode(uuid, chars);
        return new string(chars);
    }

    public int GetSuffix(Span<char> buffer) =>
        UuidBase32.Encode(uuid, buffer);

    #region IEquatable<TypeId<T>>
    
    public bool Equals(TypeId<T> other) =>
        this.Uuid.Equals(other.Uuid);
    
    #endregion

    public override bool Equals(
        [NotNullWhen(true)] object? obj) =>
        (obj is TypeId<T> typed && this.Equals(typed)) ||
        (obj is TypeId untyped && 
         TypeId<T>.prefix.Equals(untyped.Prefix) &&
         this.Uuid.Equals(untyped.Uuid));

    public override int GetHashCode() =>
        HashCode.Combine(TypeId<T>.prefix, this.Uuid);    

    public override string ToString()
    {
        var prefixLength = TypeId<T>.prefix.Length;
        var written = 0;
        Span<char> chars = stackalloc char[this.Length];
        if (prefixLength > 0)
        {
            TypeId<T>.prefix.CopyTo(chars);
            chars[prefixLength] = '_';
            written += prefixLength + 1;
        }   

        written += UuidBase32.Encode(uuid, chars[written..]);
        Debug.Assert(written == chars.Length);
        return new string(chars);
    }

    #endregion
    
    #region ISpanFormattable

    public string ToString(
        string? format, 
        IFormatProvider? formatProvider) =>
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

    #region ISpanParsable<TypeId<T>>
        
    public static TypeId<T> Parse(
        string s, 
        IFormatProvider? provider) =>
        TryParse(s.AsSpan(), provider, out var result)
            ? result
            : ThrowTypeIdFormatException(s);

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
            : ThrowTypeIdFormatException(s.ToString());

    public static bool TryParse(
        ReadOnlySpan<char> s, 
        IFormatProvider? provider, 
        out TypeId<T> result)
    {
        if (s.Length == TypeId<T>.length)
        {
            var prefixLength = TypeId<T>.prefix.Length;
            if (prefixLength > 0)
            {
                if (
                    s[..prefixLength].SequenceEqual(TypeId<T>.prefix) &&
                    s[prefixLength] == '_' &&
                    UuidBase32.TryDecode(
                        s[(prefixLength + 1)..], 
                        out var uuid))
                {
                    result = new TypeId<T>(uuid);
                    return true;
                }
            }
            else
            {
                if (UuidBase32.TryDecode(s, out var uuid))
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
            : ThrowTypeIdFormatException(utf8Text.ToString());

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
        if (!Encoding.UTF8.TryGetChars(utf8Text, buffer, out _))
        {
            result = default;
            return false;
        }

        return TryParse(buffer, provider, out result);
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
            ThrowArgumentException();
            
            static void ThrowArgumentException() =>
                throw new ArgumentException(
                    $"Object must be of type {typeof(TypeId<T>).Name}");
        }
        
        return this.CompareTo(other);
    }
    
    #endregion

    public static implicit operator TypeId(TypeId<T> typed) =>
        new(TypeId<T>.prefix, typed.Uuid);
    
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
    
    private static TypeId<T> ThrowTypeIdFormatException(string s) =>
        throw new FormatException(
            $"Invalid TypeId<{typeof(T).Name}> format: '{s}'");
    
    private static string GetPrefixFromAttribute()
    {
        var attribute = typeof(T).GetCustomAttribute<TypeIdAttribute>();
        var value = attribute?.Prefix;
        value ??= JsonNamingPolicy
            .SnakeCaseLower
            .ConvertName(typeof(T).Name);

        if (!TypeId.Parser.IsValidPrefix(value))
        {
            throw new InvalidOperationException(
                $"Prefix for type '{typeof(T).Name}' is invalid");
        }

        return value;
    }
}