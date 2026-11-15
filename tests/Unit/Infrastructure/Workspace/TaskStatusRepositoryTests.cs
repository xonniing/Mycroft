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
using Task = System.Threading.Tasks.Task;
using TaskStatusChangeOutcome = Mycroft.Server.Domain.Entities.Workspace.TaskStatusChangeOutcome;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Workspace;

public sealed class TaskStatusRepositoryTests
{
    private static readonly DateTime UPDATED_AT = new(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task ChangeStatusWithResultAsync_ShouldPreserveTaskAndAddNoEvents_WhenProjectIsArchived()
    {
        ServiceCollection services = new();
        services.AddDbContext<MycroftDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddInfrastructure(new ConfigurationBuilder().Build());
        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();

        Guid organizationId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        Guid taskId = Guid.NewGuid();
        Guid actorId = Guid.NewGuid();
        Organization organization = new(organizationId, "Tenant", "tenant.example", false);
        Project project = new()
        {
            Id = projectId,
            Name = "Archived project",
            OrganizationId = organizationId,
            IsArchived = true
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
            UpdatedAt = UPDATED_AT
        };
        task.SetEstimatedHours(2);
        task.SetInitialStatus(WorkspaceTaskStatus.ToDo);
        dbContext.AddRange(organization, project, actor, task);
        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        ITaskStatusRepository repository = scope.ServiceProvider.GetRequiredService<ITaskStatusRepository>();

        TaskStatusChangeResult result = await repository.ChangeStatusWithResultAsync(
            taskId,
            organizationId,
            WorkspaceTaskStatus.InProgress,
            null,
            actorId);

        result.Outcome.Should().Be(TaskStatusChangeOutcome.ProjectArchived);
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == taskId);
        persistedTask.Title.Should().Be("Original title");
        persistedTask.Description.Should().Be("Original description");
        persistedTask.EstimatedHours.Should().Be(2);
        persistedTask.Status.Should().Be(WorkspaceTaskStatus.ToDo);
        persistedTask.UpdatedAt.Should().Be(UPDATED_AT);
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(0);
        dbContext.ChangeTracker.Entries()
            .Where(entry => entry.Metadata.GetTableName() == "TaskStatusTransitions")
            .Should().BeEmpty();
    }

    [Fact]
    public async Task ChangeStatusWithResultAsync_ShouldPersistTransitionAndAdvanceUpdatedAt_WhenTransitionIsValid()
    {
        ServiceCollection services = new();
        services.AddDbContext<MycroftDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddInfrastructure(new ConfigurationBuilder().Build());
        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();
        MycroftDbContext dbContext = scope.ServiceProvider.GetRequiredService<MycroftDbContext>();

        Guid organizationId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        Guid taskId = Guid.NewGuid();
        Guid actorId = Guid.NewGuid();
        Organization organization = new(organizationId, "Tenant", "tenant.example", false);
        Project project = new()
        {
            Id = projectId,
            Name = "Active project",
            OrganizationId = organizationId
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
            UpdatedAt = UPDATED_AT
        };
        task.SetEstimatedHours(2);
        task.SetInitialStatus(WorkspaceTaskStatus.ToDo);
        dbContext.AddRange(organization, project, actor, task);
        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        ITaskStatusRepository repository = scope.ServiceProvider.GetRequiredService<ITaskStatusRepository>();

        TaskStatusChangeResult result = await repository.ChangeStatusWithResultAsync(
            taskId,
            organizationId,
            WorkspaceTaskStatus.InProgress,
            null,
            actorId);

        result.Outcome.Should().Be(TaskStatusChangeOutcome.Changed);
        WorkspaceTask persistedTask = await dbContext.Tasks.SingleAsync(candidate => candidate.Id == taskId);
        persistedTask.Status.Should().Be(WorkspaceTaskStatus.InProgress);
        persistedTask.UpdatedAt.Should().BeAfter(UPDATED_AT);
        persistedTask.ClosedAt.Should().BeNull();
        (await dbContext.ActivityFeedEvents.CountAsync()).Should().Be(1);
        (await dbContext.ActivityFeedEvents.SingleAsync()).Action.Should().Be(ActivityFeedAction.TaskStatusChanged);
        dbContext.ChangeTracker.Entries()
            .Where(entry => entry.Metadata.GetTableName() == "TaskStatusTransitions")
            .Should().ContainSingle();
    }
}