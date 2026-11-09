using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Infrastructure.Services;

internal sealed class TaskPurgeService(
    IServiceScopeFactory scopeFactory,
    ILogger<TaskPurgeService> logger) : BackgroundService
{
    private static readonly TimeSpan PURGE_INTERVAL = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(PURGE_INTERVAL);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken))
                {
                    return;
                }

                using IServiceScope scope = scopeFactory.CreateScope();
                ITaskTrashRepository repository = scope.ServiceProvider
                    .GetRequiredService<ITaskTrashRepository>();
                await repository.PurgeExpiredTasksAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "The task purge batch failed.");
            }
        }
    }
}