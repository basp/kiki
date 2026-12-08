namespace Kiki.Common.Data.Config;

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TypedIds.EntityFrameworkCore;

public class TodoConfiguration : IEntityTypeConfiguration<Todo>
{
    public void Configure(EntityTypeBuilder<Todo> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired()
            .HasMaxLength(1024);

        builder.Property(x => x.Completed)
            .HasColumnName("completed");

        builder.Property(x => x.Priority)
            .HasColumnName("priority");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.CompletedAt)
            .HasColumnName("completed_at");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Description);
        builder.HasIndex(x => x.Priority);

        builder.ToTable("todos");
    }
}