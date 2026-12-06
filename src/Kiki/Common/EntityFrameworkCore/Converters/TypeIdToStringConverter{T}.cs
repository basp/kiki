namespace Kiki.Common.EntityFrameworkCore.Converters;

using System.Data;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class TypeIdToStringConverter<T>() :
    ValueConverter<TypeId<T>, string>(
        convertToProviderExpression: x => 
            x.ToString(),
        convertFromProviderExpression: x => 
            TypeId.Parse<T>(x),
        new RelationalConverterMappingHints(
            size: TypeId.MaxLength, 
            dbType: DbType.AnsiString));
