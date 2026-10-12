using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Workspace;

internal sealed class ProjectUserConfiguration : IEntityTypeConfiguration<ProjectUser>
{
    private const string TABLE_NAME = "ProjectUser";

    public void Configure(EntityTypeBuilder<ProjectUser> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(projectUser => new { projectUser.ProjectId, projectUser.UserId });

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(projectUser => projectUser.ProjectId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(projectUser => projectUser.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}