using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Infrastructure.Persistence.Entities.Workspace;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Workspace;

internal sealed class TaskStatusTransitionConfiguration : IEntityTypeConfiguration<TaskStatusTransition>
{
    private const string TABLE_NAME = "TaskStatusTransitions";
    private const string BLOCKED_REASON_CONSTRAINT = "CK_TaskStatusTransitions_BlockedReason";

    private static readonly string BLOCKED_REASON_CHECK =
        $"([NewStatus] <> {(byte)WorkspaceTaskStatus.Blocked} OR ([Reason] IS NOT NULL AND LEN(LTRIM(RTRIM([Reason]))) > 0))";

    public void Configure(EntityTypeBuilder<TaskStatusTransition> builder)
    {
        builder.ToTable(TABLE_NAME, table => table.HasCheckConstraint(
            BLOCKED_REASON_CONSTRAINT,
            BLOCKED_REASON_CHECK));

        builder.HasKey(transition => transition.Id);

        builder.Property(transition => transition.Id)
            .HasColumnType("uniqueidentifier")
            .ValueGeneratedNever();

        builder.Property(transition => transition.TaskId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(transition => transition.OrganizationId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(transition => transition.PreviousStatus)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(transition => transition.NewStatus)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(transition => transition.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(transition => transition.ActorUserId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(transition => transition.ActorNameSnapshot)
            .HasColumnName("ActorName")
            .HasColumnType("nvarchar(150)")
            .IsRequired();

        builder.Property(transition => transition.TaskTitleSnapshot)
            .HasColumnType("nvarchar(255)")
            .IsRequired();

        builder.Property(transition => transition.Reason)
            .HasColumnType("nvarchar(255)");

        builder.Property(transition => transition.Changes)
            .HasColumnType("nvarchar(max)")
            .HasConversion(TaskFieldChangeJsonMapping.NullableConverter)
            .Metadata.SetValueComparer(TaskFieldChangeJsonMapping.Comparer);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(transition => transition.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}