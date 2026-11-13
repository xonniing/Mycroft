using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Workspace;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    private const string TABLE_NAME = "Projects";

    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(project => project.Id);

        builder.Property(project => project.Id)
            .ValueGeneratedNever();

        builder.Property(project => project.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(project => project.BudgetHours)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasDefaultValue(0m);

        builder.Property(project => project.OrganizationId)
            .IsRequired();

        builder.Property(project => project.ClientId)
            .IsRequired(false);

        builder.Property(project => project.IsArchived)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(project => project.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(project => project.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(project => project.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Client>()
            .WithMany()
            .HasForeignKey(project => new { project.ClientId, project.OrganizationId })
            .HasPrincipalKey(client => new { client.Id, client.OrganizationId })
            .OnDelete(DeleteBehavior.NoAction);
    }
}