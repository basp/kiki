namespace Kiki.TypedIds.EntityFrameworkCore.Converters;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class TypeIdToBytesConverter<T>() :
    ValueConverter<TypeId<T>, byte[]>(
        convertToProviderExpression: x =>
            x.Uuid.ToByteArray(bigEndian: true),
        convertFromProviderExpression: x =>
            new TypeId<T>(new Guid(x, bigEndian: true)),
        new RelationalConverterMappingHints(
            size: 16, 
            fixedLength: true));