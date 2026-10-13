using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.CoreTracking;

internal sealed class UserAbsenceConfiguration : IEntityTypeConfiguration<UserAbsence>
{
    private const string TABLE_NAME = "UserAbsence";

    private static readonly ValueConverter<DateTime, DateTime> _utcDateTimeConverter = new(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    public void Configure(EntityTypeBuilder<UserAbsence> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(userAbsence => userAbsence.Id);

        builder.Property(userAbsence => userAbsence.Id)
            .HasColumnType("uniqueidentifier")
            .ValueGeneratedNever();

        builder.Property(userAbsence => userAbsence.UserId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(userAbsence => userAbsence.OrganizationId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(userAbsence => userAbsence.StartDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(userAbsence => userAbsence.EndDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(userAbsence => userAbsence.AbsenceType)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(userAbsence => userAbsence.CreatedAt)
            .HasConversion(_utcDateTimeConverter)
            .HasColumnType("datetime2")
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(userAbsence => new { userAbsence.UserId, userAbsence.OrganizationId })
            .HasPrincipalKey(user => new { user.Id, user.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(userAbsence => userAbsence.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}