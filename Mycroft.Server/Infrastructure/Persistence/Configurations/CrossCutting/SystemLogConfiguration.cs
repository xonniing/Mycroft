using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.CrossCutting;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CrossCutting;

internal sealed class SystemLogConfiguration : IEntityTypeConfiguration<SystemLog>
{
    private const string TABLE_NAME = "SystemLogs";
    private const string LEVEL_DATE_INDEX_NAME = "IDX_SystemLogs_Level_Date";
    private const string TRACE_ID_INDEX_NAME = "IDX_SystemLogs_TraceId";

    public void Configure(EntityTypeBuilder<SystemLog> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(log => log.Id);

        builder.Property(log => log.Id)
            .ValueGeneratedNever();

        builder.Property(log => log.Level)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(log => log.Source)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(log => log.Message)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(log => log.ExceptionDetails)
            .HasColumnType("nvarchar(max)");

        builder.Property(log => log.TraceId)
            .HasMaxLength(100);

        builder.Property(log => log.OrganizationId)
            .IsRequired(false);

        builder.Property(log => log.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(log => new { log.Level, log.CreatedAt })
            .HasDatabaseName(LEVEL_DATE_INDEX_NAME)
            .IsDescending(false, true);

        builder.HasIndex(log => log.TraceId)
            .HasDatabaseName(TRACE_ID_INDEX_NAME);
    }
}