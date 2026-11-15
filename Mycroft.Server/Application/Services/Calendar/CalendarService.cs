using FluentValidation;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Application.Ports.Calendar;
using Mycroft.Server.Application.Services.Identity;

namespace Mycroft.Server.Application.Services.Calendar;

public sealed class CalendarService(
    ICalendarTaskReadRepository calendarTaskReadRepository,
    ICurrentUser currentUser,
    IValidator<CalendarTasksRequest> requestValidator) : ICalendarService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CalendarTaskResponse>> GetTasksAsync(
        CalendarTasksRequest request,
        CancellationToken cancellationToken = default)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        return await calendarTaskReadRepository.GetTasksAsync(
            request,
            currentUser.OrganizationId,
            currentUser.UserId,
            cancellationToken);
    }
}