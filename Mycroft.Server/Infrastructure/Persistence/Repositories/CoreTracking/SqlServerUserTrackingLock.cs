using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class SqlServerUserTrackingLock(MycroftDbContext dbContext)
{
    private const string SQL_SERVER_PROVIDER = "Microsoft.EntityFrameworkCore.SqlServer";
    private const string RESOURCE_PREFIX = "Mycroft:CoreTracking:User:";
    private const string ACQUIRE_LOCK_SQL = """
        DECLARE @returnCode int;
        EXEC @returnCode = sys.sp_getapplock
            @Resource = @resource,
            @LockMode = N'Exclusive',
            @LockOwner = N'Transaction',
            @LockTimeout = -1;
        SELECT @returnCode;
        """;

    /// <summary>
    /// Adquiere el bloqueo exclusivo del usuario dentro de la transacción EF actual.
    /// </summary>
    /// <param name="userId">Identificador del usuario que se serializa.</param>
    /// <param name="cancellationToken">Token para cancelar la espera del bloqueo.</param>
    public async Task AcquireAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (dbContext.Database.ProviderName != SQL_SERVER_PROVIDER)
        {
            throw new InvalidOperationException("User tracking locks require the SQL Server EF Core provider.");
        }

        IDbContextTransaction efTransaction = dbContext.Database.CurrentTransaction
            ?? throw new InvalidOperationException("A user tracking lock requires an active EF Core transaction.");
        DbConnection connection = dbContext.Database.GetDbConnection();
        DbTransaction transaction = efTransaction.GetDbTransaction();

        if (!ReferenceEquals(transaction.Connection, connection))
        {
            throw new InvalidOperationException("The user tracking lock must use the active EF Core connection.");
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
        if (result is not int returnCode)
        {
            throw new InvalidOperationException("SQL Server did not return a user tracking lock status.");
        }

        if (returnCode < 0)
        {
            throw new InvalidOperationException(
                $"SQL Server failed to acquire the user tracking lock (return code {returnCode}).");
        }
    }
}
