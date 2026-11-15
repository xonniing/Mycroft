using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure;
using Mycroft.Server.Infrastructure.Persistence;
using Xunit;
using Task = System.Threading.Tasks.Task;
using TaskUpdateOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskUpdateOutcome;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.UnitTests.Infrastructure.Workspace;

public sealed class TaskDueDateRepositoryTests
{
    private static readonly DateTime UPDATED_AT = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task RescheduleDueDateAsync_ShouldPersistNewDayAndPreserveTimeAndOtherFields()
    {
        using ServiceProvider provider = CreateProvider();
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        TestData data = await SeedAsync(dbContext, dueDate: new DateTime(2026, 11, 14, 17, 45, 0));
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.RescheduleDueDateAsync(
            data.TaskId,
            data.OrganizationId,
            new DateTime(2026, 11, 19),
            UPDATED_AT,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Updated);
        dbContext.ChangeTracker.Clear();
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(task => task.Id == data.TaskId);
        persistedTask.DueDate.Should().Be(new DateTime(2026, 11, 19, 17, 45, 0));
        persistedTask.Title.Should().Be("Original title");
        persistedTask.Description.Should().Be("Original description");
        persistedTask.Status.Should().Be(WorkspaceTaskStatus.ToDo);
        (await dbContext.ActivityFeedEvents.SingleAsync()).Changes.Should().ContainSingle(change =>
            change.Field == nameof(WorkspaceTask.DueDate));
    }

    [Fact]
    public async Task RescheduleDueDateAsync_ShouldReturnConflictWithoutMutation_WhenTimestampIsStale()
    {
        using ServiceProvider provider = CreateProvider();
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        DateTime dueDate = new(2026, 11, 14, 17, 45, 0);
        TestData data = await SeedAsync(dbContext, dueDate: dueDate);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.RescheduleDueDateAsync(
            data.TaskId,
            data.OrganizationId,
            new DateTime(2026, 11, 19),
            UPDATED_AT.AddSeconds(-1),
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.Conflict);
        (await dbContext.Tasks.SingleAsync(task => task.Id == data.TaskId)).DueDate.Should().Be(dueDate);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task RescheduleDueDateAsync_ShouldReturnArchivedWithoutMutation_WhenProjectIsArchived()
    {
        using ServiceProvider provider = CreateProvider();
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();
        DateTime dueDate = new(2026, 11, 14, 17, 45, 0);
        TestData data = await SeedAsync(dbContext, dueDate, projectIsArchived: true);
        ITaskRepository repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

        TaskUpdateResult result = await repository.RescheduleDueDateAsync(
            data.TaskId,
            data.OrganizationId,
            new DateTime(2026, 11, 19),
            UPDATED_AT,
            data.ActorId);

        result.Outcome.Should().Be(TaskUpdateOutcome.ProjectArchived);
        (await dbContext.Tasks.SingleAsync(task => task.Id == data.TaskId)).DueDate.Should().Be(dueDate);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
    }

    private static ServiceProvider CreateProvider()
    {
        ServiceCollection services = new();
        services.AddDbContext<MycroftDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddInfrastructure(new ConfigurationBuilder().Build());
        return services.BuildServiceProvider();
    }

    private static async Task<TestData> SeedAsync(
        MycroftDbContext dbContext,
        DateTime? dueDate,
        bool projectIsArchived = false)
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
            UpdatedAt = UPDATED_AT
        };
        task.SetEstimatedHours(2);
        dbContext.AddRange(organization, project, actor, task);
        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        return new TestData(organizationId, projectId, taskId, actorId);
    }

    private sealed record TestData(Guid OrganizationId, Guid ProjectId, Guid TaskId, Guid ActorId);
}