using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.Identity;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CoreTracking;

internal sealed class TimeEntryConfiguration : IEntityTypeConfiguration<TimeEntry>
{
    private const string TABLE_NAME = "TimeEntries";
    private const string OVERLAP_INDEX_NAME = "IDX_TimeEntries_Overlap";

    private static readonly ValueConverter<DateTime, DateTime> _utcDateTimeConverter = new(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    public void Configure(EntityTypeBuilder<TimeEntry> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(timeEntry => timeEntry.Id);

        builder.Property(timeEntry => timeEntry.Id)
            .HasColumnType("uniqueidentifier")
            .ValueGeneratedNever();

        builder.Property(timeEntry => timeEntry.TaskId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(timeEntry => timeEntry.UserId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(timeEntry => timeEntry.OrganizationId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(timeEntry => timeEntry.StartTime)
            .HasConversion(_utcDateTimeConverter)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(timeEntry => timeEntry.EndTime)
            .HasConversion(_utcDateTimeConverter)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(timeEntry => timeEntry.DurationMinutes)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(timeEntry => timeEntry.CreatedAt)
            .HasConversion(_utcDateTimeConverter)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<WorkspaceTask>()
            .WithMany()
            .HasForeignKey(timeEntry => new { timeEntry.TaskId, timeEntry.OrganizationId })
            .HasPrincipalKey(task => new { task.Id, task.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(timeEntry => new { timeEntry.UserId, timeEntry.OrganizationId })
            .HasPrincipalKey(user => new { user.Id, user.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(timeEntry => timeEntry.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(timeEntry => new
            {
                timeEntry.UserId,
                timeEntry.StartTime,
                timeEntry.EndTime
            })
            .HasDatabaseName(OVERLAP_INDEX_NAME);
    }
}