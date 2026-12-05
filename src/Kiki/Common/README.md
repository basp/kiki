# `Kid`

`Kid` is a lightweight `readonly record struct` wrapper around a `Guid`. Its string form is a fixed-width, 22-character base-62 encoding, intended to make IDs shorter at API boundaries than conventional GUID text.

`Kid.New()` creates a UUIDv7-backed value. The type can also wrap any `Guid` directly, and parsing does not require the value to be UUIDv7.

```csharp
var kid = Kid.New();
var text = kid.ToString();
var parsed = Kid.Parse(text, provider: null);
```

The UUIDv7 `017F22E2-79B0-7CC3-98C4-DC0C0C07398F` is encoded as `02p5oQZoHTv0zeY5yG21K3`.

## Encoding and ordering

The implementation treats the GUID's 16 bytes as one unsigned 128-bit integer in big-endian order, then converts that integer to base 62. Encoding repeatedly divides by 62 and writes each remainder as a digit from right to left. The result is padded with leading zeroes to exactly 22 characters, so leading zero bits are not lost. Parsing performs the inverse: it accumulates the base-62 digits into a `UInt128`, writes that value as 16 big-endian bytes, and constructs the `Guid` using the same byte order.

| Constant | Value | Purpose |
| --- | --- | --- |
| `Alphabet` | `0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz` | Maps digit values 0–61 to characters. |
| `Base` | `62` | Radix used by the conversion; it matches the alphabet length. |
| `EncodedLength` | `22` | Fixed width sufficient for every 128-bit value: `62^21 < 2^128 <= 62^22`. |
| `ByteLength` | `16` | Size of a GUID and its 128-bit representation. |

The alphabet is in ascending ASCII order. As a result, ordinal comparison of two fixed-width encoded strings follows the unsigned numeric order of their GUID bytes. UUIDv7 places its timestamp at the start of those big-endian bytes, so IDs with different timestamps sort chronologically under ordinal string comparison. This does not guarantee creation order for IDs with the same timestamp, and values that were not generated as UUIDv7 have no chronological ordering guarantee.

## Parsing

`Kid` implements `IParsable<Kid>`, which supports framework parsing from string values such as route or query parameters. `TryParse` returns `false` for null or whitespace input, strings that are not exactly 22 characters, characters outside the alphabet, and values that exceed `UInt128`. `Parse` throws `FormatException` when parsing fails. The format provider is currently unused because the encoding is culture-independent.

Parsing does not validate the UUID version or variant. Every accepted 128-bit number becomes a `Guid`, including values that are not UUIDv7.

## ASP.NET Core JSON and database storage

`KidExtensions.UseKindIds()` registers `KidJsonConverter` on ASP.NET Core HTTP JSON options; the application calls it from `ConfigureHttpJsonOptions`. The converter writes a `Kid` using its base-62 `ToString()` representation. Its read path instead calls `Utf8JsonReader.GetGuid()`, so it expects a GUID string accepted by that API and does **not** read the base-62 string that the write path emits. JSON serialization and deserialization are therefore not symmetric; `IParsable<Kid>` does not change the converter's JSON behavior.

The EF Core todo configuration converts `Kid` to its underlying `Guid` for storage and reconstructs the wrapper when reading. The database therefore stores the GUID value, not the 22-character API representation.