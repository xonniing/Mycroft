using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.Identity;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CoreTracking;

internal sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    private const string TABLE_NAME = "Attachments";
    private const string EXACTLY_ONE_PARENT_CHECK_CONSTRAINT = "CK_Attachments_ExactlyOneParent";
    private const string EXACTLY_ONE_PARENT_CHECK_SQL = "([TaskId] IS NOT NULL AND [CommentId] IS NULL) OR ([TaskId] IS NULL AND [CommentId] IS NOT NULL)";

    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable(TABLE_NAME, tableBuilder =>
            tableBuilder.HasCheckConstraint(
                EXACTLY_ONE_PARENT_CHECK_CONSTRAINT,
                EXACTLY_ONE_PARENT_CHECK_SQL));

        builder.HasKey(attachment => attachment.Id);

        builder.Property(attachment => attachment.Id)
            .HasColumnType("uniqueidentifier")
            .ValueGeneratedNever();

        builder.Property(attachment => attachment.GuidName)
            .HasColumnType("nvarchar(100)")
            .IsRequired();

        builder.Property(attachment => attachment.OriginalName)
            .HasColumnType("nvarchar(255)")
            .IsRequired();

        builder.Property(attachment => attachment.MimeType)
            .HasColumnType("nvarchar(50)")
            .IsRequired();

        builder.Property(attachment => attachment.FileSize)
            .HasColumnType("int")
            .IsRequired();

        builder.Property(attachment => attachment.OrganizationId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(attachment => attachment.TaskId)
            .HasColumnType("uniqueidentifier");

        builder.Property(attachment => attachment.CommentId)
            .HasColumnType("uniqueidentifier");

        builder.HasIndex(attachment => attachment.GuidName)
            .IsUnique();

        builder.HasOne<WorkspaceTask>()
            .WithMany()
            .HasForeignKey(attachment => new { attachment.TaskId, attachment.OrganizationId })
            .HasPrincipalKey(task => new { task.Id, task.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Comment>()
            .WithMany()
            .HasForeignKey(attachment => new { attachment.CommentId, attachment.OrganizationId })
            .HasPrincipalKey(comment => new { comment.Id, comment.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(attachment => attachment.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}