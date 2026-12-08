namespace Kiki.TypedIds.EntityFrameworkCore.Converters;

using System.Data;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public class TypeIdToStringConverter() :
    ValueConverter<TypeId, string>(
        convertToProviderExpression: 
            x => x.ToString(),
        convertFromProviderExpression: 
            x => TypeId.Parse(x),
        new RelationalConverterMappingHints(
            size: TypeIdConstants.MaxLength, 
            dbType: DbType.AnsiString));