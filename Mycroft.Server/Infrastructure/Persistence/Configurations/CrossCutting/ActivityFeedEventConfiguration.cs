using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.CrossCutting;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CrossCutting;

internal sealed class ActivityFeedEventConfiguration : IEntityTypeConfiguration<ActivityFeedEvent>
{
    private const string TABLE_NAME = "ActivityFeedEvents";

    public void Configure(EntityTypeBuilder<ActivityFeedEvent> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(activityFeedEvent => activityFeedEvent.Id);

        builder.Property(activityFeedEvent => activityFeedEvent.Id)
            .HasColumnType("uniqueidentifier")
            .ValueGeneratedNever();

        builder.Property(activityFeedEvent => activityFeedEvent.ActorUserId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(activityFeedEvent => activityFeedEvent.ActorNameSnapshot)
            .HasColumnName("ActorName")
            .HasColumnType("nvarchar(150)")
            .IsRequired();

        builder.Property(activityFeedEvent => activityFeedEvent.Action)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasColumnType("nvarchar(50)")
            .IsRequired();

        builder.Property(activityFeedEvent => activityFeedEvent.TaskId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(activityFeedEvent => activityFeedEvent.TaskTitleSnapshot)
            .HasColumnType("nvarchar(255)")
            .IsRequired();

        builder.Property(activityFeedEvent => activityFeedEvent.OrganizationId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(activityFeedEvent => activityFeedEvent.PreviousStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasColumnType("nvarchar(50)");

        builder.Property(activityFeedEvent => activityFeedEvent.NewStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasColumnType("nvarchar(50)");

        builder.Property(activityFeedEvent => activityFeedEvent.Reason)
            .HasMaxLength(255)
            .HasColumnType("nvarchar(255)");

        builder.Property(activityFeedEvent => activityFeedEvent.Changes)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .HasConversion(TaskFieldChangeJsonMapping.Converter)
            .Metadata.SetValueComparer(TaskFieldChangeJsonMapping.Comparer);

        builder.Property(activityFeedEvent => activityFeedEvent.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasIndex(activityFeedEvent => new
            {
                activityFeedEvent.OrganizationId,
                activityFeedEvent.CreatedAt
            })
            .HasDatabaseName("IDX_ActivityFeedEvents_Organization_CreatedAt");
    }
}