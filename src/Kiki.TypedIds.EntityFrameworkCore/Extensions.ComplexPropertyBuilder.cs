namespace Kiki.TypedIds.EntityFrameworkCore;

using TypedIds;
using Converters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static partial class Extensions
{
    public static ComplexTypePropertyBuilder<TypeId<T>> HasTypeIdToBytesConversion<T>(
        this ComplexTypePropertyBuilder<TypeId<T>> builder) =>
        builder.HasConversion(new TypeIdToBytesConverter<T>());
    
    public static ComplexTypePropertyBuilder<TypeId<T>?> HasTypeIdToBytesConversion<T>(
        this ComplexTypePropertyBuilder<TypeId<T>?> builder) =>
        builder.HasConversion(new TypeIdToBytesConverter<T>());

    public static ComplexTypePropertyBuilder<TypeId<T>> HasTypeIdToStringConversion<T>(
        this ComplexTypePropertyBuilder<TypeId<T>> builder) =>
        builder.HasConversion(new TypeIdToStringConverter<T>());
    
    public static ComplexTypePropertyBuilder<TypeId<T>?> HasTypeIdToStringConversion<T>(
        this ComplexTypePropertyBuilder<TypeId<T>?> builder) =>
        builder.HasConversion(new TypeIdToStringConverter<T>());

    public static ComplexTypePropertyBuilder<TypeId> HasTypeIdToStringConversion(
        this ComplexTypePropertyBuilder<TypeId> builder) =>
        builder.HasConversion(new TypeIdToStringConverter());
    
    public static ComplexTypePropertyBuilder<TypeId?> HasTypeIdToStringConversion(
        this ComplexTypePropertyBuilder<TypeId?> builder) =>
        builder.HasConversion(new TypeIdToStringConverter());
}