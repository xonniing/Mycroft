using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.Identity;

internal sealed class SqlServerAuthenticationChallengeLock(MycroftDbContext dbContext)
{
    private const string SQL_SERVER_PROVIDER = "Microsoft.EntityFrameworkCore.SqlServer";
    private const string RESOURCE_PREFIX = "Mycroft:Identity:AuthenticationChallenge:User:";
    private const string ACQUIRE_LOCK_SQL = """
        DECLARE @returnCode int;
        EXEC @returnCode = sys.sp_getapplock
            @Resource = @resource,
            @LockMode = N'Exclusive',
            @LockOwner = N'Transaction',
            @LockTimeout = -1;
        SELECT @returnCode;
        """;

    public async Task AcquireAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (dbContext.Database.ProviderName != SQL_SERVER_PROVIDER)
        {
            throw new InvalidOperationException("Authentication challenge locks require SQL Server.");
        }

        IDbContextTransaction efTransaction = dbContext.Database.CurrentTransaction
            ?? throw new InvalidOperationException("An authentication challenge lock requires an active transaction.");
        DbConnection connection = dbContext.Database.GetDbConnection();
        DbTransaction transaction = efTransaction.GetDbTransaction();

        if (!ReferenceEquals(transaction.Connection, connection))
        {
            throw new InvalidOperationException("The authentication challenge lock must use the active EF connection.");
        }

        await using DbCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandType = CommandType.Text;
        command.CommandText = ACQUIRE_LOCK_SQL;

        DbParameter resourceParameter = command.CreateParameter();
        resourceParameter.ParameterName = "@resource";
        resourceParameter.DbType = DbType.String;
        resourceParameter.Size = 255;
        resourceParameter.Value = $"{RESOURCE_PREFIX}{userId:N}";
        command.Parameters.Add(resourceParameter);

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        if (result is not int returnCode || returnCode < 0)
        {
            throw new InvalidOperationException("SQL Server failed to acquire the authentication challenge lock.");
        }
    }
}