namespace Kiki.Common.Data;

using Domain;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) :
    DbContext(options)
{
    public DbSet<Todo> Todos { get; set; }

    public DbSet<Kitchen> Kitchens { get; set; }
    
    public DbSet<Workspace> Workspaces { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TodoConfiguration());
        modelBuilder.ApplyConfiguration(new KitchenConfiguration());
        modelBuilder.ApplyConfiguration(new WorkspaceConfiguration());
    }
}