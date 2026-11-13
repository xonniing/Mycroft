using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Infrastructure.Persistence;
using Mycroft.Server.Infrastructure.Persistence.Repositories.Workspace;
using Task = System.Threading.Tasks.Task;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.Workspace;

public sealed class ProjectRepositoryTests
{
    [Fact]
    public async Task AddAsync_ShouldPersistProjectWithoutClient()
    {
        await using MycroftDbContext dbContext = CreateDbContext();
        ProjectRepository repository = new(dbContext);
        Project project = CreateProject(Guid.NewGuid(), Guid.NewGuid());

        await repository.AddAsync(project);

        Project persistedProject = await dbContext.Projects.SingleAsync();
        persistedProject.Id.Should().Be(project.Id);
        persistedProject.ClientId.Should().BeNull();
    }

    [Fact]
    public async Task UpdateNameAsync_ShouldOnlyUpdateActiveProjectInOrganization()
    {
        await using MycroftDbContext dbContext = CreateDbContext();
        Guid organizationId = Guid.NewGuid();
        Project project = CreateProject(Guid.NewGuid(), organizationId);
        Project archivedProject = CreateProject(Guid.NewGuid(), organizationId);
        archivedProject.IsArchived = true;
        dbContext.Projects.AddRange(project, archivedProject);
        await dbContext.SaveChangesAsync();
        ProjectRepository repository = new(dbContext);

        bool updated = await repository.UpdateNameAsync(project.Id, organizationId, "Renamed project");
        bool archivedUpdated = await repository.UpdateNameAsync(archivedProject.Id, organizationId, "Wrong name");
        bool crossOrganizationUpdated = await repository.UpdateNameAsync(project.Id, Guid.NewGuid(), "Wrong organization");

        updated.Should().BeTrue();
        archivedUpdated.Should().BeFalse();
        crossOrganizationUpdated.Should().BeFalse();
        (await dbContext.Projects.SingleAsync(candidate => candidate.Id == project.Id)).Name.Should().Be("Renamed project");
        (await dbContext.Projects.SingleAsync(candidate => candidate.Id == archivedProject.Id)).Name.Should().Be(archivedProject.Name);
    }

    [Fact]
    public async Task SoftDeleteAsync_ShouldMarkActiveProjectAndPreserveRow()
    {
        await using MycroftDbContext dbContext = CreateDbContext();
        Guid organizationId = Guid.NewGuid();
        Project project = CreateProject(Guid.NewGuid(), organizationId);
        Project archivedProject = CreateProject(Guid.NewGuid(), organizationId);
        archivedProject.IsArchived = true;
        dbContext.Projects.AddRange(project, archivedProject);
        await dbContext.SaveChangesAsync();
        ProjectRepository repository = new(dbContext);

        bool deleted = await repository.SoftDeleteAsync(project.Id, organizationId);
        bool archivedDeleted = await repository.SoftDeleteAsync(archivedProject.Id, organizationId);
        bool crossOrganizationDeleted = await repository.SoftDeleteAsync(project.Id, Guid.NewGuid());

        deleted.Should().BeTrue();
        archivedDeleted.Should().BeFalse();
        crossOrganizationDeleted.Should().BeFalse();
        (await dbContext.Projects.SingleAsync(candidate => candidate.Id == project.Id)).IsDeleted.Should().BeTrue();
        (await dbContext.Projects.SingleAsync(candidate => candidate.Id == archivedProject.Id)).IsDeleted.Should().BeFalse();
        (await dbContext.Projects.CountAsync()).Should().Be(2);
    }

    [Fact]
    public void ProjectConfiguration_ShouldAllowNullClientId()
    {
        using MycroftDbContext dbContext = CreateDbContext();

        bool clientIdIsNullable = dbContext.Model.FindEntityType(typeof(Project))!
            .FindProperty(nameof(Project.ClientId))!
            .IsNullable;

        clientIdIsNullable.Should().BeTrue();
    }

    private static MycroftDbContext CreateDbContext()
    {
        DbContextOptions<MycroftDbContext> options = new DbContextOptionsBuilder<MycroftDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new MycroftDbContext(options);
    }

    private static Project CreateProject(Guid projectId, Guid organizationId)
    {
        return new Project
        {
            Id = projectId,
            Name = "Original project",
            OrganizationId = organizationId
        };
    }
}