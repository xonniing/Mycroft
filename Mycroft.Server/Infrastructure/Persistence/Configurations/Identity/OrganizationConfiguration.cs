using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Identity;

internal sealed class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    private const string TABLE_NAME = "Organizations";
    private const string DOMAIN_CHECK_CONSTRAINT = "CK_Organizations_IsPersonal_DomainName";
    private const string DOMAIN_CHECK_SQL = "([IsPersonal] = 1 AND [DomainName] IS NULL) OR ([IsPersonal] = 0 AND [DomainName] IS NOT NULL)";
    private const string DOMAIN_INDEX_NAME = "IDX_Organizations_Domain";
    private const string DOMAIN_INDEX_FILTER = "[DomainName] IS NOT NULL";

    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable(TABLE_NAME, table => table.HasCheckConstraint(DOMAIN_CHECK_CONSTRAINT, DOMAIN_CHECK_SQL));

        builder.HasKey(organization => organization.Id);

        builder.Property(organization => organization.Id)
            .ValueGeneratedNever();

        builder.Property(organization => organization.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(organization => organization.DomainName)
            .HasMaxLength(100);

        builder.Property(organization => organization.IsPersonal)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(organization => organization.AzureDevOpsUrl)
            .HasMaxLength(255);

        builder.Property(organization => organization.AzureDevOpsPat)
            .HasMaxLength(512);

        builder.Property(organization => organization.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(organization => organization.DomainName)
            .HasDatabaseName(DOMAIN_INDEX_NAME)
            .IsUnique()
            .HasFilter(DOMAIN_INDEX_FILTER);
    }
}