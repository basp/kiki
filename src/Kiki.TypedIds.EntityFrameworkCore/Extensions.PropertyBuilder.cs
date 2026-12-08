namespace Kiki.TypedIds.EntityFrameworkCore;

using TypedIds;
using Converters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static partial class Extensions
{
    public static PropertyBuilder<TypeId<T>> HasTypeIdToBytesConversion<T>(
        this PropertyBuilder<TypeId<T>> builder) =>
        builder.HasConversion(new TypeIdToBytesConverter<T>());
    
    public static PropertyBuilder<TypeId<T>?> HasTypeIdToBytesConversion<T>(
        this PropertyBuilder<TypeId<T>?> builder) =>
        builder.HasConversion(new TypeIdToBytesConverter<T>());
    
    public static PropertyBuilder<TypeId<T>> HasTypeIdToStringConversion<T>(
        this PropertyBuilder<TypeId<T>> builder) =>
        builder.HasConversion(new TypeIdToStringConverter<T>());

    public static PropertyBuilder<TypeId<T>?> HasTypeIdToStringConversion<T>(
        this PropertyBuilder<TypeId<T>?> builder) =>
        builder.HasConversion(new TypeIdToStringConverter<T>());

    public static PropertyBuilder<TypeId> HasTypeIdToStringConversion(
        this PropertyBuilder<TypeId> builder) =>
        builder.HasConversion(new TypeIdToStringConverter());
    
    public static PropertyBuilder<TypeId?> HasTypeIdConversion(
        this PropertyBuilder<TypeId?> builder) =>
        builder.HasConversion(new TypeIdToStringConverter());
}