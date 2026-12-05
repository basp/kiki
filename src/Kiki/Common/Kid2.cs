namespace Kiki.Common;

using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;

public readonly record struct Kid2(Guid Value) : IParsable<Kid2>
{
    // ASCII-sorted alphabet preserves UUIDv7 chronological sort order.
    private const string Alphabet = 
        "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    private const int EncodedLength = 22;
    private const int Base = 62;

    public static Kid2 New() => new Kid2(Guid.CreateVersion7());
    
    public static Kid2 Parse(string s, IFormatProvider? provider)
    {
        return !Kid2.TryParse(s, provider, out var kid) 
            ? throw new FormatException() 
            : kid;
    }

    public static bool TryParse(
        [NotNullWhen(true)] string? s, 
        IFormatProvider? provider, 
        out Kid2 result)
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
                >= 'A' and <= 'Z' => c - 'A' + 10,
                >= 'a' and <= 'z' => c - 'a' + 36,
                _ => -1
            };

            if (val < 0)
            {
                return false;
            }

            number = (number * 62) + (uint)val;
        }

        Span<byte> bytes = stackalloc byte[16];
        BinaryPrimitives.WriteUInt128BigEndian(bytes, number);
        result = new Kid2(new Guid(bytes, bigEndian: true));
        return true;
    }
    
    public override string ToString()
    {
        Span<byte> bytes = stackalloc byte[16];
        // Write big-endian bytes so the UUIDv7 timestamp remains at the start
        // of the encoded string.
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