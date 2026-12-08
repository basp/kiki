namespace Kiki.Common.Data.Config;

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TypedIds.EntityFrameworkCore;

public class TimeEntryConfiguration : IEntityTypeConfiguration<TimeEntry>
{
    public void Configure(EntityTypeBuilder<TimeEntry> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.WorkspaceId)
            .HasColumnName("workspace_id")
            .HasTypeIdToStringConversion();
        
        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.HasKey(x => x.Id);

        builder.ToTable("time_entries");
    }
}