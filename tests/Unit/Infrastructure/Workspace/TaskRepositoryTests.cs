using System.Data.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure;
using Mycroft.Server.Infrastructure.Persistence;
using Task = System.Threading.Tasks.Task;
using TaskUpdateOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateOutcome;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Workspace;

public sealed class TaskRepositoryTests
{
    private static readonly DateTime UPDATED_AT = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task UpdateAsync_ShouldNotMutateTaskOrAddEvents_WhenProjectIsArchived()
    {
        SaveChangesCounter saveChangesCounter = new();
        using ServiceProvider provider = CreateProvider(saveChangesCounter);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        TestData data = await SeedAsync(dbContext, projectIsArchived: true);
        saveChangesCounter.Reset();
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Updated title",
            "Updated description",
            8,
            data.ProjectId,
            WorkspaceTaskStatus.InProgress,
            null,
            UPDATED_AT,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.ProjectArchived);
        WorkspaceTask task = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        task.Title.Should().Be("Original title");
        task.Description.Should().Be("Original description");
        task.EstimatedHours.Should().Be(2);
        task.Status.Should().Be(WorkspaceTaskStatus.ToDo);
        task.UpdatedAt.Should().Be(UPDATED_AT);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
        GetTrackedTransitions(dbContext).Should().BeEmpty();
        saveChangesCounter.Count.Should().Be(0);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotMutateTaskOrAddEvents_WhenExpectedUpdatedAtIsStale()
    {
        SaveChangesCounter saveChangesCounter = new();
        using ServiceProvider provider = CreateProvider(saveChangesCounter);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        TestData data = await SeedAsync(dbContext);
        saveChangesCounter.Reset();
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Updated title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            UPDATED_AT.AddSeconds(-1),
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Conflict);
        WorkspaceTask task = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        task.Title.Should().Be("Original title");
        task.UpdatedAt.Should().Be(UPDATED_AT);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
        GetTrackedTransitions(dbContext).Should().BeEmpty();
        saveChangesCounter.Count.Should().Be(0);
    }

    [Fact]
    public async Task UpdateAsync_ShouldAllowEdit_WhenExpectedAndPersistedUpdatedAtAreNull()
    {
        using ServiceProvider provider = CreateProvider(new SaveChangesCounter());
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        TestData data = await SeedAsync(dbContext, updatedAtIsNull: true);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Updated title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            null,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Updated);
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        persistedTask.Title.Should().Be("Updated title");
        persistedTask.UpdatedAt.Should().NotBeNull();
        (await dbContext.ActivityFeedEvents.SingleAsync()).Action.Should().Be(ActivityFeedAction.TaskUpdated);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnConflictWithoutChanges_WhenExpectedUpdatedAtIsNullAndPersistedValueIsNotNull()
    {
        SaveChangesCounter saveChangesCounter = new();
        using ServiceProvider provider = CreateProvider(saveChangesCounter);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        TestData data = await SeedAsync(dbContext);
        saveChangesCounter.Reset();
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Updated title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            null,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Conflict);
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        persistedTask.Title.Should().Be("Original title");
        persistedTask.UpdatedAt.Should().Be(UPDATED_AT);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
        GetTrackedTransitions(dbContext).Should().BeEmpty();
        saveChangesCounter.Count.Should().Be(0);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotChangeTimestampOrAddEvents_WhenNoFieldsChanged()
    {
        SaveChangesCounter saveChangesCounter = new();
        using ServiceProvider provider = CreateProvider(saveChangesCounter);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        TestData data = await SeedAsync(dbContext);
        saveChangesCounter.Reset();
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Original title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            UPDATED_AT,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.NoOp);
        WorkspaceTask task = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        task.UpdatedAt.Should().Be(UPDATED_AT);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
        GetTrackedTransitions(dbContext).Should().BeEmpty();
        saveChangesCounter.Count.Should().Be(0);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistDueDateAndNullDueDate()
    {
        using SqliteConnection connection = CreateRelationalConnection();
        using ServiceProvider provider = CreateRelationalProvider(connection);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        TestData data = await SeedAsync(dbContext);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        DateTime dueDate = new(2026, 11, 15);
        WorkspaceTask taskWithDueDate = CreateTask(data, "Task with due date", dueDate);
        WorkspaceTask taskWithoutDueDate = CreateTask(data, "Task without due date", null);

        (await repository.AddAsync(taskWithDueDate, null)).Should().BeTrue();
        (await repository.AddAsync(taskWithoutDueDate, null)).Should().BeTrue();

        dbContext.ChangeTracker.Clear();
        WorkspaceTask persistedTaskWithDueDate = await dbContext.Tasks.SingleAsync(task => task.Id == taskWithDueDate.Id);
        WorkspaceTask persistedTaskWithoutDueDate = await dbContext.Tasks.SingleAsync(task => task.Id == taskWithoutDueDate.Id);
        persistedTaskWithDueDate.DueDate.Should().Be(dueDate);
        persistedTaskWithoutDueDate.DueDate.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistDueDateAndRecordChange()
    {
        using SqliteConnection connection = CreateRelationalConnection();
        using ServiceProvider provider = CreateRelationalProvider(connection);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        TestData data = await SeedAsync(dbContext);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        DateTime dueDate = new(2026, 11, 15);

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Original title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            UPDATED_AT,
            data.ActorId,
            dueDate: dueDate);

        result.Outcome.Should().Be(TaskUpdateOutcome.Updated);
        dbContext.ChangeTracker.Clear();
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(task => task.Id == data.TaskId);
        persistedTask.DueDate.Should().Be(dueDate);
        ActivityFeedEvent activity = await dbContext.ActivityFeedEvents.SingleAsync();
        activity.Changes.Should().ContainSingle(change => change.Field == nameof(WorkspaceTask.DueDate))
            .Which.Should().Match<TaskFieldChange>(change =>
                Equals(change.PreviousValue, null) && Equals(change.NewValue, "2026-11-15T00:00:00"));
    }

    [Fact]
    public async Task UpdateAsync_ShouldClearDueDateAndRecordChange()
    {
        DateTime previousDueDate = new(2026, 11, 14);
        using SqliteConnection connection = CreateRelationalConnection();
        using ServiceProvider provider = CreateRelationalProvider(connection);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        TestData data = await SeedAsync(dbContext, dueDate: previousDueDate);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Original title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            UPDATED_AT,
            data.ActorId,
            dueDate: null);

        result.Outcome.Should().Be(TaskUpdateOutcome.Updated);
        dbContext.ChangeTracker.Clear();
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(task => task.Id == data.TaskId);
        persistedTask.DueDate.Should().BeNull();
        ActivityFeedEvent activity = await dbContext.ActivityFeedEvents.SingleAsync();
        activity.Changes.Should().ContainSingle(change => change.Field == nameof(WorkspaceTask.DueDate))
            .Which.Should().Match<TaskFieldChange>(change =>
                Equals(change.PreviousValue, "2026-11-14T00:00:00") && change.NewValue == null);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistBlockedReasonAndAddTaskUpdatedEvent_WhenOnlyReasonChanges()
    {
        using SqliteConnection connection = CreateRelationalConnection();
        using ServiceProvider provider = CreateRelationalProvider(connection);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        TestData data = await SeedAsync(
            dbContext,
            initialStatus: WorkspaceTaskStatus.Blocked,
            blockedReason: "Previous reason");
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Original title",
            "Original description",
            2,
            data.ProjectId,
            WorkspaceTaskStatus.Blocked,
            "Updated reason",
            UPDATED_AT,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Updated);
        GetTrackedTransitions(dbContext).Should().BeEmpty();

        await using MycroftDbContext verificationContext = CreateRelationalContext(connection);
        WorkspaceTask persistedTask = await verificationContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        persistedTask.BlockedReason.Should().Be("Updated reason");
        ActivityFeedEvent persistedActivity = await verificationContext.ActivityFeedEvents.SingleAsync();
        persistedActivity.Action.Should().Be(ActivityFeedAction.TaskUpdated);
        persistedActivity.Changes.Should().ContainSingle(change => change.Field == "BlockedReason")
            .Which.Should().Match<TaskFieldChange>(change =>
                Equals(change.PreviousValue, "Previous reason")
                && Equals(change.NewValue, "Updated reason"));
        (await ReadTransitionCountAsync(verificationContext)).Should().Be(0);
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistOneTransitionEventWithAllChanges_WhenStatusChangesToDone()
    {
        using SqliteConnection connection = CreateRelationalConnection();
        using ServiceProvider provider = CreateRelationalProvider(connection);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        TestData data = await SeedAsync(dbContext, initialStatus: WorkspaceTaskStatus.InReview);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Updated title",
            "Updated description",
            5,
            data.ProjectId,
            WorkspaceTaskStatus.Done,
            null,
            UPDATED_AT,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Updated);
        await using MycroftDbContext verificationContext = CreateRelationalContext(connection);
        ActivityFeedEvent activity = await verificationContext.ActivityFeedEvents.SingleAsync();
        activity.Action.Should().Be(ActivityFeedAction.TaskStatusChanged);
        activity.PreviousStatus.Should().Be(WorkspaceTaskStatus.InReview);
        activity.NewStatus.Should().Be(WorkspaceTaskStatus.Done);
        activity.Changes.Should().HaveCount(4);
        activity.Changes.Should().Contain(change => change.Field == "Title"
            && Equals(change.PreviousValue, "Original title")
            && Equals(change.NewValue, "Updated title"));
        activity.Changes.Should().Contain(change => change.Field == "Description"
            && Equals(change.PreviousValue, "Original description")
            && Equals(change.NewValue, "Updated description"));
        activity.Changes.Should().Contain(change => change.Field == "EstimatedHours"
            && Equals(change.PreviousValue, 2)
            && Equals(change.NewValue, 5));
        activity.Changes.Should().Contain(change => change.Field == "Status"
            && Equals(change.PreviousValue, (int)WorkspaceTaskStatus.InReview)
            && Equals(change.NewValue, (int)WorkspaceTaskStatus.Done));
        (await verificationContext.ActivityFeedEvents.CountAsync(item => item.Action == ActivityFeedAction.TaskUpdated))
            .Should().Be(0);
        (await ReadTransitionCountAsync(verificationContext)).Should().Be(1);
        WorkspaceTask task = await verificationContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        task.UpdatedAt.Should().BeAfter(UPDATED_AT);
        task.ClosedAt.Should().NotBeNull();
        task.ClosedAt.Should().BeOnOrAfter(UPDATED_AT);
    }

    [Fact]
    public async Task UpdateAsync_ShouldRollbackTaskAndEvent_WhenDatabaseWriteFailsAfterExecutingCommand()
    {
        using SqliteConnection connection = CreateRelationalConnection();
        WriteFailureInterceptor writeFailureInterceptor = new();
        using ServiceProvider provider = CreateRelationalProvider(connection, writeFailureInterceptor);
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        TestData data = await SeedAsync(dbContext);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
        writeFailureInterceptor.Arm();

        Func<Task> update = () => repository.UpdateAsync(
            data.TaskId,
            data.OrganizationId,
            "Updated title",
            "Updated description",
            5,
            data.ProjectId,
            WorkspaceTaskStatus.ToDo,
            null,
            UPDATED_AT,
            data.ActorId);

        await update.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Injected failure after executed database write.");
        writeFailureInterceptor.ExecutedWriteCount.Should().Be(1);

        await using MycroftDbContext verificationContext = CreateRelationalContext(connection);
        WorkspaceTask persistedTask = await verificationContext.Tasks.SingleAsync(candidate => candidate.Id == data.TaskId);
        persistedTask.Title.Should().Be("Original title");
        persistedTask.Description.Should().Be("Original description");
        persistedTask.EstimatedHours.Should().Be(2);
        persistedTask.UpdatedAt.Should().Be(UPDATED_AT);
        (await verificationContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
        (await ReadTransitionCountAsync(verificationContext)).Should().Be(0);
    }

    private static ServiceProvider CreateProvider(SaveChangesCounter saveChangesCounter)
    {
        ServiceCollection services = new();
        services.AddDbContext<MycroftDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString())
                .AddInterceptors(saveChangesCounter));
        services.AddInfrastructure(new ConfigurationBuilder().Build());
        return services.BuildServiceProvider();
    }

    private static SqliteConnection CreateRelationalConnection()
    {
        SqliteConnection connection = new("Data Source=:memory:");
        connection.Open();
        connection.CreateFunction<string, int>("LEN", value => value.Length);
        return connection;
    }

    private static ServiceProvider CreateRelationalProvider(
        SqliteConnection connection,
        params IInterceptor[] additionalInterceptors)
    {
        ServiceCollection services = new();
        services.AddDbContext<MycroftDbContext>(options => options
            .UseSqlite(connection)
            .AddInterceptors([new SqliteSchemaCompatibilityInterceptor(), .. additionalInterceptors]));
        services.AddInfrastructure(new ConfigurationBuilder().Build());
        return services.BuildServiceProvider();
    }

    private static MycroftDbContext CreateRelationalContext(SqliteConnection connection)
    {
        DbContextOptions<MycroftDbContext> options = new DbContextOptionsBuilder<MycroftDbContext>()
            .UseSqlite(connection)
            .AddInterceptors(new SqliteSchemaCompatibilityInterceptor())
            .Options;
        return new MycroftDbContext(options);
    }

    private static async Task<int> ReadTransitionCountAsync(MycroftDbContext dbContext)
    {
        return await dbContext.Database.SqlQueryRaw<int>(
            "SELECT COUNT(*) AS Value FROM TaskStatusTransitions").SingleAsync();
    }

    private static async Task<TestData> SeedAsync(
        MycroftDbContext dbContext,
        bool projectIsArchived = false,
        WorkspaceTaskStatus initialStatus = WorkspaceTaskStatus.ToDo,
        string? blockedReason = null,
        bool updatedAtIsNull = false,
        DateTime? dueDate = null)
    {
        Guid organizationId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        Guid taskId = Guid.NewGuid();
        Guid actorId = Guid.NewGuid();
        Organization organization = new(organizationId, "Tenant", "tenant.example", false);
        Project project = new()
        {
            Id = projectId,
            Name = "Original project",
            OrganizationId = organizationId,
            IsArchived = projectIsArchived
        };
        User actor = new(actorId, "actor@example.test", "hash", "Task Actor", organizationId);
        WorkspaceTask task = new()
        {
            Id = taskId,
            Title = "Original title",
            Description = "Original description",
            ProjectId = projectId,
            OrganizationId = organizationId,
            CreatedById = actorId,
            CreatedAt = UPDATED_AT.AddDays(-1),
            StartDate = UPDATED_AT.AddDays(-1),
            DueDate = dueDate,
            UpdatedAt = updatedAtIsNull ? null : UPDATED_AT
        };
        task.SetEstimatedHours(2);
        task.SetInitialStatus(initialStatus, blockedReason);

        dbContext.AddRange(organization, project, actor, task);
        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        return new TestData(organizationId, projectId, taskId, actorId);
    }

    private static WorkspaceTask CreateTask(TestData data, string title, DateTime? dueDate)
    {
        WorkspaceTask task = new()
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = "Task description",
            ProjectId = data.ProjectId,
            OrganizationId = data.OrganizationId,
            CreatedById = data.ActorId,
            CreatedAt = UPDATED_AT,
            StartDate = UPDATED_AT,
            DueDate = dueDate
        };
        task.SetEstimatedHours(2);
        return task;
    }

    private static IReadOnlyCollection<Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry> GetTrackedTransitions(
        MycroftDbContext dbContext)
    {
        return dbContext.ChangeTracker.Entries()
            .Where(entry => entry.Metadata.GetTableName() == "TaskStatusTransitions")
            .ToArray();
    }

    private sealed record TestData(Guid OrganizationId, Guid ProjectId, Guid TaskId, Guid ActorId);

    private sealed class SaveChangesCounter : SaveChangesInterceptor
    {
        public int Count { get; private set; }

        public void Reset() => Count = 0;

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            Count++;
            return ValueTask.FromResult(result);
        }
    }

    private sealed class SqliteSchemaCompatibilityInterceptor : DbCommandInterceptor
    {
        public override InterceptionResult<int> NonQueryExecuting(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result)
        {
            TranslateSqlServerDdl(command);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            TranslateSqlServerDdl(command);
            return ValueTask.FromResult(result);
        }

        private static void TranslateSqlServerDdl(DbCommand command)
        {
            command.CommandText = command.CommandText
                .Replace("nvarchar(max)", "TEXT", StringComparison.OrdinalIgnoreCase)
                .Replace("SYSUTCDATETIME()", "CURRENT_TIMESTAMP", StringComparison.OrdinalIgnoreCase);
        }
    }

    private sealed class WriteFailureInterceptor : DbCommandInterceptor
    {
        private bool _armed;

        public int ExecutedWriteCount { get; private set; }

        public void Arm() => _armed = true;

        public override DbDataReader ReaderExecuted(
            DbCommand command,
            CommandExecutedEventData eventData,
            DbDataReader result)
        {
            ThrowAfterExecutedWrite(command);
            return result;
        }

        public override ValueTask<DbDataReader> ReaderExecutedAsync(
            DbCommand command,
            CommandExecutedEventData eventData,
            DbDataReader result,
            CancellationToken cancellationToken = default)
        {
            ThrowAfterExecutedWrite(command);
            return ValueTask.FromResult(result);
        }

        public override int NonQueryExecuted(
            DbCommand command,
            CommandExecutedEventData eventData,
            int result)
        {
            ThrowAfterExecutedWrite(command);
            return result;
        }

        public override ValueTask<int> NonQueryExecutedAsync(
            DbCommand command,
            CommandExecutedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            ThrowAfterExecutedWrite(command);
            return ValueTask.FromResult(result);
        }

        public override object? ScalarExecuted(
            DbCommand command,
            CommandExecutedEventData eventData,
            object? result)
        {
            ThrowAfterExecutedWrite(command);
            return result;
        }

        public override ValueTask<object?> ScalarExecutedAsync(
            DbCommand command,
            CommandExecutedEventData eventData,
            object? result,
            CancellationToken cancellationToken = default)
        {
            ThrowAfterExecutedWrite(command);
            return ValueTask.FromResult(result);
        }

        private void ThrowAfterExecutedWrite(DbCommand command)
        {
            if (!_armed
                || !command.CommandText.Contains("INSERT", StringComparison.OrdinalIgnoreCase)
                    && !command.CommandText.Contains("UPDATE", StringComparison.OrdinalIgnoreCase)
                    && !command.CommandText.Contains("DELETE", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _armed = false;
            ExecutedWriteCount++;
            throw new InvalidOperationException("Injected failure after executed database write.");
        }
    }
}