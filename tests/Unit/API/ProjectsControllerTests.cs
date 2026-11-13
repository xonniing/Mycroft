using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Mycroft.Server.Application.Contracts.Projects;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Services.Projects;
using Mycroft.Server.Controllers;
using System.Reflection;
using Xunit;

namespace Mycroft.Server.UnitTests.API;

public sealed class ProjectsControllerTests
{
    [Fact]
    public async Task GetProjectsAsync_ShouldReturnProjectsForAuthenticatedUser()
    {
        IReadOnlyList<ProjectDto> projects = [new ProjectDto(Guid.NewGuid(), "Project")];
        Mock<IProjectManagementService> projectService = new();
        projectService.Setup(service => service.GetProjectsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(projects);
        ProjectsController controller = new(projectService.Object);

        ActionResult<IReadOnlyList<ProjectDto>> result = await controller.GetProjectsAsync(CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeSameAs(projects);
        projectService.Verify(service => service.GetProjectsAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task CreateProjectAsync_ShouldReturnCreatedProjectId()
    {
        CreateProjectRequest request = new() { Name = "Project" };
        Guid projectId = Guid.NewGuid();
        Mock<IProjectManagementService> projectService = new();
        projectService.Setup(service => service.CreateAsync(request, CancellationToken.None)).ReturnsAsync(projectId);
        ProjectsController controller = new(projectService.Object);

        IActionResult result = await controller.CreateProjectAsync(request, CancellationToken.None);

        ObjectResult created = result.Should().BeOfType<ObjectResult>().Subject;
        created.StatusCode.Should().Be(StatusCodes.Status201Created);
        created.Value.Should().BeEquivalentTo(new { id = projectId });
    }

    [Fact]
    public async Task CreateProjectAsync_ShouldMapValidationToBadRequest()
    {
        CreateProjectRequest request = new() { Name = "" };
        Mock<IProjectManagementService> projectService = new();
        projectService.Setup(service => service.CreateAsync(request, CancellationToken.None))
            .ThrowsAsync(new ValidationException([new ValidationFailure("Name", "Name is required.")]));
        ProjectsController controller = new(projectService.Object);

        IActionResult result = await controller.CreateProjectAsync(request, CancellationToken.None);

        BadRequestObjectResult badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ValidationProblemDetails>()
            .Which.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task UpdateProjectAsync_ShouldReturnNotFoundWhenProjectIsUnavailable()
    {
        Guid projectId = Guid.NewGuid();
        Mock<IProjectManagementService> projectService = new();
        projectService.Setup(service => service.UpdateNameAsync(
                projectId,
                It.IsAny<UpdateProjectRequest>(),
                CancellationToken.None))
            .ThrowsAsync(new KeyNotFoundException());
        ProjectsController controller = new(projectService.Object);

        IActionResult result = await controller.UpdateProjectAsync(
            projectId,
            new UpdateProjectRequest { Name = "Project" },
            CancellationToken.None);

        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public void Controller_ShouldRestrictOnlyManagementActionsToManagerAndAdmin()
    {
        Type controllerType = typeof(ProjectsController);
        AuthorizeAttribute? controllerAuthorization = controllerType.GetCustomAttribute<AuthorizeAttribute>();
        MethodInfo getAction = controllerType.GetMethod(nameof(ProjectsController.GetProjectsAsync))!;
        MethodInfo[] managementActions =
        [
            controllerType.GetMethod(nameof(ProjectsController.CreateProjectAsync))!,
            controllerType.GetMethod(nameof(ProjectsController.UpdateProjectAsync))!,
            controllerType.GetMethod(nameof(ProjectsController.DeleteProjectAsync))!
        ];

        controllerAuthorization.Should().NotBeNull();
        getAction.GetCustomAttribute<AuthorizeAttribute>().Should().BeNull();
        managementActions.Should().AllSatisfy(action =>
            action.GetCustomAttribute<AuthorizeAttribute>()!.Roles.Should().Be("2,3"));
    }
}