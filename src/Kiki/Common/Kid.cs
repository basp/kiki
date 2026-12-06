namespace Kiki.Common;

using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;

public readonly record struct Kid(Guid Value) : IParsable<Kid>
{
    // ASCII-sorted alphabet preserves UUIDv7 chronological sort order.
    private const string Alphabet = 
        "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    private const int EncodedLength = 22;
    private const int Base = 62;
    private const int UppercaseOffset = 10;
    private const int LowercaseOffset = 36;
    private const int ByteLength = 16;

    public static Kid New() => new(Guid.CreateVersion7());
    
    public static Kid Parse(string s, IFormatProvider? provider)
    {
        return !Kid.TryParse(s, provider, out var kid) 
            ? throw new FormatException() 
            : kid;
    }

    public static bool TryParse(
        [NotNullWhen(true)] string? s, 
        IFormatProvider? provider, 
        out Kid result)
    {
        result = default;

        if (string.IsNullOrWhiteSpace(s))
        {
            return false;
        }
        
        if (s.Length != EncodedLength)
        {
            result = default;
            return false;
        }

        UInt128 number = 0;
        foreach (var c in s)
        {
            var val = c switch
            {
                >= '0' and <= '9' => c - '0',
                >= 'A' and <= 'Z' => c - 'A' + UppercaseOffset,
                >= 'a' and <= 'z' => c - 'a' + LowercaseOffset,
                _ => -1
            };

            if (val < 0)
            {
                return false;
            }
            
            if (number > (UInt128.MaxValue - (uint)val ) / Base)
            {
                return false;
            }

            number = (number * Base) + (uint)val;
        }

        Span<byte> bytes = stackalloc byte[ByteLength];
        BinaryPrimitives.WriteUInt128BigEndian(bytes, number);
        result = new Kid(new Guid(bytes, bigEndian: true));
        return true;
    }
    
    public override string ToString()
    {
        // Write big-endian bytes so the UUIDv7 timestamp remains at the start
        // of the encoded string.
        Span<byte> bytes = stackalloc byte[ByteLength];
        this.Value.TryWriteBytes(bytes, bigEndian: true, out _);
        var number = BinaryPrimitives.ReadUInt128BigEndian(bytes);
        return string.Create(EncodedLength, number, static (span, num) =>
        {
            for (var i = EncodedLength - 1; i >= 0; i--)
            {
                (num, var remainder) = 
                    UInt128.DivRem(num, Base);
                span[i] = Alphabet[(int)remainder];
            }
        });
    }
}