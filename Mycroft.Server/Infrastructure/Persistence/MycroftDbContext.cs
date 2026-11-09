using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Infrastructure.Persistence.Entities.Workspace;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence;

public sealed class MycroftDbContext(DbContextOptions<MycroftDbContext> options) : DbContext(options)
{
    private const string TASK_PROJECT_STATUS_INDEX = "IDX_Tasks_Project_Status";
    private const string TASK_ASSIGNEE_ACTIVE_INDEX = "IDX_Tasks_Assignee_Active";
    private const string RELEASE_PROJECT_NAME_INDEX = "IDX_Releases_Project_Name";

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectUser> ProjectUsers => Set<ProjectUser>();
    public DbSet<WorkspaceTask> Tasks => Set<WorkspaceTask>();
    internal DbSet<TaskStatusTransition> TaskStatusTransitions => Set<TaskStatusTransition>();
    public DbSet<Release> Releases => Set<Release>();
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<UserAbsence> UserAbsences => Set<UserAbsence>();
    public DbSet<UserActionLog> UserActionLogs => Set<UserActionLog>();
    public DbSet<ActivityFeedEvent> ActivityFeedEvents => Set<ActivityFeedEvent>();
    public DbSet<SystemLog> SystemLogs => Set<SystemLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MycroftDbContext).Assembly);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(entityType => entityType.ClrType.Namespace == typeof(Client).Namespace))
        {
            foreach (IMutableIndex index in entityType.GetIndexes()
                         .Where(index => !IsApprovedWorkspaceIndex(index))
                         .ToArray())
            {
                entityType.RemoveIndex(index);
            }
        }

        base.OnModelCreating(modelBuilder);
    }

    private static bool IsApprovedWorkspaceIndex(IMutableIndex index)
    {
        return index.GetDatabaseName() is TASK_PROJECT_STATUS_INDEX
            or TASK_ASSIGNEE_ACTIVE_INDEX
            or RELEASE_PROJECT_NAME_INDEX;
    }
}