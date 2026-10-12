using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Workspace;

internal sealed class ReleaseConfiguration : IEntityTypeConfiguration<Release>
{
    private const string TABLE_NAME = "Releases";
    private const string PROJECT_NAME_INDEX = "IDX_Releases_Project_Name";

    public void Configure(EntityTypeBuilder<Release> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(release => release.Id);

        builder.Property(release => release.Id)
            .ValueGeneratedNever();

        builder.Property(release => release.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(release => release.ProjectId)
            .IsRequired();

        builder.Property(release => release.OrganizationId)
            .IsRequired();

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(release => release.ProjectId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(release => release.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(release => new { release.ProjectId, release.Name })
            .HasDatabaseName(PROJECT_NAME_INDEX)
            .IsUnique();
    }
}