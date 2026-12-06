namespace Kiki.TypeId.EntityFrameworkCore.Converters;

using System.Data;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class TypeIdToStringConverter<T>() :
    ValueConverter<TypeId<T>, byte[]>(
        convertToProviderExpression: x => 
            x.Uuid.ToByteArray(bigEndian: true),
        convertFromProviderExpression: x => 
            new TypeId<T>(new Guid(x, bigEndian: true)),
        new RelationalConverterMappingHints(
            size: TypeId.MaxLength, 
            dbType: DbType.AnsiString));
