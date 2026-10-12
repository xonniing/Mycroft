using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.Identity;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CoreTracking;

internal sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    private const string TABLE_NAME = "Comments";

    private static readonly ValueConverter<DateTime, DateTime> _utcDateTimeConverter = new(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(comment => comment.Id);

        builder.HasAlternateKey(comment => new { comment.Id, comment.OrganizationId });

        builder.Property(comment => comment.Id)
            .HasColumnType("uniqueidentifier")
            .ValueGeneratedNever();

        builder.Property(comment => comment.TaskId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(comment => comment.UserId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(comment => comment.OrganizationId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(comment => comment.Content)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(comment => comment.CreatedAt)
            .HasConversion(_utcDateTimeConverter)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<WorkspaceTask>()
            .WithMany()
            .HasForeignKey(comment => new { comment.TaskId, comment.OrganizationId })
            .HasPrincipalKey(task => new { task.Id, task.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(comment => new { comment.UserId, comment.OrganizationId })
            .HasPrincipalKey(user => new { user.Id, user.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(comment => comment.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}