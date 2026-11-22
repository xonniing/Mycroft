using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Contracts.Projects;
using Mycroft.Server.Application.Contracts.Tasks;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Application.Services.Calendar;
using Mycroft.Server.Application.Ports.Tasks;
using Mycroft.Server.Application.Services.CoreTracking;
using Mycroft.Server.Application.Services.Dashboard;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Application.Services.Projects;
using Mycroft.Server.Application.Services.Tasks;
using Mycroft.Server.Application.Validators.CoreTracking;
using Mycroft.Server.Application.Validators.Calendar;
using Mycroft.Server.Application.Validators.Identity;
using Mycroft.Server.Application.Validators.Projects;
using Mycroft.Server.Application.Validators.Tasks;

namespace Mycroft.Server.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IUserDirectoryService, UserDirectoryService>();
        services.AddScoped<IOwnProfileService, OwnProfileService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IAttachmentService, AttachmentService>();
        services.AddScoped<ITimeTrackingService, TimeTrackingService>();
        services.AddScoped<IUserAbsenceService, UserAbsenceService>();
        services.AddScoped<IDailyTimeSummaryService, DailyTimeSummaryService>();
        services.AddScoped<IMonthlyTimeSummaryService, MonthlyTimeSummaryService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ICalendarService, CalendarService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<ITaskDueDateService, TaskDueDateService>();
        services.AddScoped<ITaskStatusService, TaskStatusService>();
        services.AddScoped<ITaskTrashService, TaskTrashService>();
        services.AddScoped<ITaskHistoryService, TaskHistoryService>();
        services.AddScoped<IProjectManagementService, ProjectManagementService>();

        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddScoped<IValidator<UpdateOwnProfileRequest>, UpdateOwnProfileRequestValidator>();
        services.AddScoped<IValidator<CreateCommentRequest>, CreateCommentRequestValidator>();
        services.AddScoped<IValidator<UpdateCommentRequest>, UpdateCommentRequestValidator>();
        services.AddScoped<IValidator<CreateTimeEntryRequest>, CreateTimeEntryRequestValidator>();
        services.AddScoped<IValidator<CreateUserAbsenceRequest>, CreateUserAbsenceRequestValidator>();
        services.AddScoped<IValidator<UploadAttachmentRequest>, UploadAttachmentRequestValidator>();
        services.AddScoped<IValidator<CreateTaskRequest>, CreateTaskRequestValidator>();
        services.AddScoped<IValidator<UpdateTaskRequest>, UpdateTaskRequestValidator>();
        services.AddScoped<IValidator<RescheduleTaskDueDateRequest>, RescheduleTaskDueDateRequestValidator>();
        services.AddScoped<IValidator<CreateProjectRequest>, CreateProjectRequestValidator>();
        services.AddScoped<IValidator<UpdateProjectRequest>, UpdateProjectRequestValidator>();
        services.AddScoped<IValidator<TaskFilterRequest>, TaskFilterRequestValidator>();
        services.AddScoped<IValidator<CalendarTasksRequest>, CalendarTasksRequestValidator>();
        services.AddScoped<IValidator<ChangeTaskStatusRequest>, ChangeTaskStatusRequestValidator>();
        services.AddScoped<IValidator<TrashTaskRequest>, TaskTrashRequestValidator>();

        return services;
    }
}