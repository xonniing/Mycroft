using Microsoft.EntityFrameworkCore;

namespace Mycroft.Server.Infrastructure.Persistence;

// DbContext inicial — se irán agregando DbSets conforme se modelen las entidades
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplicar todas las configuraciones IEntityTypeConfiguration<T> de este assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
