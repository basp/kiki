namespace Kiki.Common.Data;

using Domain;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) :
    DbContext(options)
{
    public DbSet<Todo> Todos { get; set; }
}