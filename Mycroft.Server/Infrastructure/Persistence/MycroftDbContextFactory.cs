using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Mycroft.Server.Infrastructure.Persistence;

public sealed class MycroftDbContextFactory : IDesignTimeDbContextFactory<MycroftDbContext>
{
    public MycroftDbContext CreateDbContext(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddUserSecrets<MycroftDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        string? connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set CONNECTION_STRING or ConnectionStrings:DefaultConnection to create MycroftDbContext at design time.");
        }

        DbContextOptionsBuilder<MycroftDbContext> optionsBuilder = new();
        optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            sqlOptions.EnableRetryOnFailure(maxRetryCount: 5));

        return new MycroftDbContext(optionsBuilder.Options);
    }
}