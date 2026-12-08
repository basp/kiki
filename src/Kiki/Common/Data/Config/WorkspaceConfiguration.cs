namespace Kiki.Common.Data;

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TypedIds.EntityFrameworkCore;

public class WorkspaceConfiguration :
    IEntityTypeConfiguration<Workspace>
{
    public void Configure(EntityTypeBuilder<Workspace> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasTypeIdToStringConversion();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired();
        
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at");
        
        builder.HasKey(x => x.Id);
        
        builder.HasIndex(x => x.Name);

        builder.ToTable("workspaces");
    }
}