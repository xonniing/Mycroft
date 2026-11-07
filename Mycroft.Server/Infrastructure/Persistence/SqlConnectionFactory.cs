using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace Mycroft.Server.Infrastructure.Persistence;

internal sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public DbConnection CreateConnection()
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");
        }

        return new SqlConnection(connectionString);
    }
}