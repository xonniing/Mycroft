using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Workspace;

internal sealed class TaskConfiguration : IEntityTypeConfiguration<WorkspaceTask>
{
    private const string TABLE_NAME = "Tasks";
    private const string PROJECT_STATUS_INDEX = "IDX_Tasks_Project_Status";
    private const string ASSIGNEE_ACTIVE_INDEX = "IDX_Tasks_Assignee_Active";
    private const string ASSIGNEE_ACTIVE_INDEX_FILTER = "[IsDeleted] = 0";

    public void Configure(EntityTypeBuilder<WorkspaceTask> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(task => task.Id);

        builder.HasAlternateKey(task => new { task.Id, task.OrganizationId });

        builder.Property(task => task.Id)
            .ValueGeneratedNever();

        builder.Property(task => task.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(task => task.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(task => task.Status)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(task => task.EstimatedHours)
            .IsRequired();

        builder.Property(task => task.ExternalId);

        builder.Property(task => task.ProjectId)
            .IsRequired();

        builder.Property(task => task.OrganizationId)
            .IsRequired();

        builder.Property(task => task.CreatedById)
            .IsRequired();

        builder.Property(task => task.AssigneeId);

        builder.Property(task => task.ReleaseId);

        builder.Property(task => task.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(task => task.StartDate)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(task => task.DueDate)
            .HasColumnType("datetime2");

        builder.Property(task => task.ClosedAt)
            .HasColumnType("datetime2");

        builder.Property(task => task.UpdatedAt)
            .HasColumnType("datetime2")
            .IsConcurrencyToken();

        builder.Property(task => task.BlockedReason)
            .HasColumnType("nvarchar(255)")
            .HasMaxLength(255);

        builder.Property(task => task.DeletedAt)
            .HasColumnType("datetime2");

        builder.Property(task => task.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false)
            .IsConcurrencyToken();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(task => task.ProjectId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(task => task.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(task => task.CreatedById)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(task => task.AssigneeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Release>()
            .WithMany()
            .HasForeignKey(task => task.ReleaseId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(task => new { task.ProjectId, task.Status })
            .HasDatabaseName(PROJECT_STATUS_INDEX);

        builder.HasIndex(task => task.AssigneeId)
            .HasDatabaseName(ASSIGNEE_ACTIVE_INDEX)
            .HasFilter(ASSIGNEE_ACTIVE_INDEX_FILTER);
    }
}