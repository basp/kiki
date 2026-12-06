namespace Kiki.TypeId.EntityFrameworkCore;

using Converters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static partial class TypeIdExtensions
{
    public static PropertyBuilder<TypeId<T>> HasTypeIdToBytesConversions<T>(
        this PropertyBuilder<TypeId<T>> builder) =>
        builder.HasConversion(new TypeIdToBytesConverter<T>());
    
    public static PropertyBuilder<TypeId<T>?> HasTypeIdToBytesConversions<T>(
        this PropertyBuilder<TypeId<T>?> builder) =>
        builder.HasConversion(new TypeIdToBytesConverter<T>());
    
    public static PropertyBuilder<TypeId<T>> HasTypeIdToStringConversions<T>(
        this PropertyBuilder<TypeId<T>> builder) =>
        builder.HasConversion(new TypeIdToStringConverter<T>());

    public static PropertyBuilder<TypeId<T>?> HasTypeIdToStringConversions<T>(
        this PropertyBuilder<TypeId<T>?> builder) =>
        builder.HasConversion(new TypeIdToStringConverter<T>());

    public static PropertyBuilder<TypeId> HasTypeIdToStringConversion(
        this PropertyBuilder<TypeId> builder) =>
        builder.HasConversion(new TypeIdToStringConverter());
    
    public static PropertyBuilder<TypeId?> HasTypeIdConversions<T>(
        this PropertyBuilder<TypeId?> builder) =>
        builder.HasConversion(new TypeIdToStringConverter());
}