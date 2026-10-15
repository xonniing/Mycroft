using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CrossCutting;

internal sealed class UserActionLogConfiguration : IEntityTypeConfiguration<UserActionLog>
{
    private const string TABLE_NAME = "UserActionLogs";
    private const string TENANT_TASK_INDEX_NAME = "IDX_UserActionLogs_Tenant_Task";

    public void Configure(EntityTypeBuilder<UserActionLog> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(log => log.Id);

        builder.Property(log => log.Id)
            .ValueGeneratedNever();

        builder.Property(log => log.UserId);

        builder.Property(log => log.TaskId)
            .IsRequired();

        builder.Property(log => log.OrganizationId)
            .IsRequired();

        builder.Property(log => log.ActionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(log => log.TaskSnapshot)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(log => log.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(log => log.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(log => new { log.OrganizationId, log.TaskId, log.CreatedAt })
            .HasDatabaseName(TENANT_TASK_INDEX_NAME)
            .IsDescending(false, false, true);
    }
}