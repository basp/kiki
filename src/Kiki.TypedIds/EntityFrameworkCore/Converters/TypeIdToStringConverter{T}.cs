namespace Kiki.TypedIds.EntityFrameworkCore.Converters;

using System.Data;
using TypedIds;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class TypeIdToStringConverter<T>() :
    ValueConverter<TypeId<T>, string>(
        convertToProviderExpression: x => 
            x.ToString(),
        convertFromProviderExpression: x => 
            TypeId.Parse<T>(x),
        new RelationalConverterMappingHints(
            size: TypeIdConstants.MaxLength, 
            dbType: DbType.AnsiString));
