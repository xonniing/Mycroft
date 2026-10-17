using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Identity;

internal sealed class AuthenticationChallengeConfiguration : IEntityTypeConfiguration<AuthenticationChallenge>
{
    private const string TABLE_NAME = "AuthenticationChallenges";
    private const string USER_ACTIVE_INDEX_NAME = "UX_AuthenticationChallenges_User_NonTerminal";
    private const string USER_ACTIVE_INDEX_FILTER = "[TerminalAtUtc] IS NULL";

    public void Configure(EntityTypeBuilder<AuthenticationChallenge> builder)
    {
        builder.ToTable(TABLE_NAME);
        builder.HasKey(challenge => challenge.Id);

        builder.Property(challenge => challenge.Id)
            .ValueGeneratedNever();

        builder.Property(challenge => challenge.UserId)
            .IsRequired();

        builder.Property(challenge => challenge.CodeDigest)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(challenge => challenge.IssuedAtUtc)
            .IsRequired();

        builder.Property(challenge => challenge.ExpiresAtUtc)
            .IsRequired();

        builder.Property(challenge => challenge.Status)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(challenge => challenge.FailedAttempts)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(challenge => challenge.ConsumedAtUtc);
        builder.Property(challenge => challenge.InvalidatedAtUtc);
        builder.Property(challenge => challenge.TerminalAtUtc);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(challenge => challenge.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(challenge => challenge.UserId)
            .IsUnique()
            .HasDatabaseName(USER_ACTIVE_INDEX_NAME)
            .HasFilter(USER_ACTIVE_INDEX_FILTER);
    }
}