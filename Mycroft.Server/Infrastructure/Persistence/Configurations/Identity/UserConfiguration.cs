using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Identity;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const string TABLE_NAME = "Users";
    private const string EMAIL_INDEX_NAME = "IDX_Users_Email";
    private const string EMAIL_INDEX_FILTER = "[IsDeleted] = 0";
    private const string ORGANIZATION_INDEX_NAME = "IDX_Users_Organization";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(user => user.Id);

        builder.HasAlternateKey(user => new { user.Id, user.OrganizationId });

        builder.Property(user => user.Id)
            .ValueGeneratedNever();

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(user => user.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.Role)
            .HasConversion<byte>()
            .IsRequired()
            .HasDefaultValue(UserRole.Employee)
            .HasSentinel((UserRole)0);

        builder.Property(user => user.AccountType)
            .HasConversion<byte>()
            .IsRequired()
            .HasDefaultValue(AccountType.Corporate)
            .HasSentinel((AccountType)0);

        builder.Property(user => user.OrganizationId)
            .IsRequired();

        builder.Property(user => user.EmailNotificationsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(user => user.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(user => user.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(user => user.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(user => user.Email)
            .HasDatabaseName(EMAIL_INDEX_NAME)
            .IsUnique()
            .HasFilter(EMAIL_INDEX_FILTER);

        builder.HasIndex(user => user.OrganizationId)
            .HasDatabaseName(ORGANIZATION_INDEX_NAME);
    }
}