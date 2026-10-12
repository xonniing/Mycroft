using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Persistence;

public sealed class MycroftDbContext(DbContextOptions<MycroftDbContext> options) : DbContext(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MycroftDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}