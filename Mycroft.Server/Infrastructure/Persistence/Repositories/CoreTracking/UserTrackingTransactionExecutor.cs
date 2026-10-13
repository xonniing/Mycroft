using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CoreTracking;

internal sealed class UserTrackingTransactionExecutor(
    MycroftDbContext dbContext,
    SqlServerUserTrackingLock userTrackingLock)
{
    /// <summary>
    /// Ejecuta una operación de tracking serializada y reintentable dentro de una transacción EF.
    /// </summary>
    /// <typeparam name="TResult">Tipo del resultado de la operación.</typeparam>
    /// <param name="userId">Usuario cuyo tracking se serializa.</param>
    /// <param name="operationId">Identificador estable de la fila escrita y de su verificación.</param>
    /// <param name="operation">Delegado de base de datos que reutiliza operationId en todos los intentos.</param>
    /// <param name="verifySucceeded">Comprueba, consultando por operationId, si un commit incierto se confirmó.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>El resultado del delegado cuando la transacción se confirma o se verifica como confirmada.</returns>
    public async Task<TResult> ExecuteAsync<TResult>(
        Guid userId,
        Guid operationId,
        Func<MycroftDbContext, Guid, CancellationToken, Task<TResult>> operation,
        Func<MycroftDbContext, Guid, CancellationToken, Task<bool>> verifySucceeded,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(verifySucceeded);

        IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();
        TResult result = await executionStrategy.ExecuteInTransactionAsync<TResult>(
            async attemptCancellationToken =>
            {
                await userTrackingLock.AcquireAsync(userId, attemptCancellationToken);
                TResult operationResult = await operation(
                    dbContext,
                    operationId,
                    attemptCancellationToken);
                await dbContext.SaveChangesAsync(
                    acceptAllChangesOnSuccess: false,
                    attemptCancellationToken);
                return operationResult;
            },
            attemptCancellationToken => verifySucceeded(
                dbContext,
                operationId,
                attemptCancellationToken),
            IsolationLevel.ReadCommitted,
            cancellationToken);

        dbContext.ChangeTracker.AcceptAllChanges();
        return result;
    }
}
