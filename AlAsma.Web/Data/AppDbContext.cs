using AlAsma.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AlAsma.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Null-forgiving to satisfy nullable reference checks; EF will populate these sets.
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Sale> Sales { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply external IEntityTypeConfiguration<T> implementations for a cleaner separation
        // of concerns and to keep DbContext focused on orchestration.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
