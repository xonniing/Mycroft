using FluentValidation;
using FluentValidation.Results;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.CoreTracking;

public sealed class TimeTrackingService(
    ITimeEntryRepository timeEntryRepository,
    ITrackingTaskReadRepository trackingTaskReadRepository,
    ITimeZoneProvider timeZoneProvider,
    ICurrentUser currentUser,
    IValidator<CreateTimeEntryRequest> createValidator) : ITimeTrackingService
{
    /// <inheritdoc />
    public async Task<TimeEntryDto> CreateAsync(
        CreateTimeEntryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        TrackingTaskDto? task = await trackingTaskReadRepository.GetEligibleTaskAsync(
            request.TaskId,
            currentUser.OrganizationId,
            cancellationToken);

        if (task is null)
        {
            throw new KeyNotFoundException("The eligible task does not exist in this organization.");
        }

        DateTime localStartTime = DateTime.SpecifyKind(request.StartTime!.Value, DateTimeKind.Unspecified);
        DateTime localEndTime = DateTime.SpecifyKind(request.EndTime!.Value, DateTimeKind.Unspecified);
        DateTime startTimeUtc = ConvertLocalTimeToUtc(localStartTime, nameof(request.StartTime));
        DateTime endTimeUtc = ConvertLocalTimeToUtc(localEndTime, nameof(request.EndTime));
        DateTime utcNow = DateTime.UtcNow;

        TimeEntry timeEntry = TimeEntry.Create(
            Guid.NewGuid(),
            request.TaskId,
            currentUser.UserId,
            currentUser.OrganizationId,
            startTimeUtc,
            endTimeUtc,
            utcNow);

        DateTime lastIncludedLocalEndTime = TimeZoneInfo.ConvertTimeFromUtc(
            endTimeUtc.AddTicks(-1),
            timeZoneProvider.TimeZone);

        await timeEntryRepository.AddAsync(
            timeEntry,
            DateOnly.FromDateTime(localStartTime),
            DateOnly.FromDateTime(lastIncludedLocalEndTime),
            cancellationToken);

        return new TimeEntryDto(
            timeEntry.Id,
            timeEntry.TaskId,
            timeEntry.StartTime,
            timeEntry.EndTime,
            timeEntry.DurationMinutes,
            timeEntry.CreatedAt);
    }

    /// <inheritdoc />
    public TimeContextDto GetTimeContext()
    {
        return new TimeContextDto(timeZoneProvider.TimeZoneId, DateTime.UtcNow);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TrackingTaskDto>> GetEligibleTasksAsync(
        CancellationToken cancellationToken = default)
    {
        return trackingTaskReadRepository.GetEligibleTasksAsync(
            currentUser.OrganizationId,
            cancellationToken);
    }

    private DateTime ConvertLocalTimeToUtc(DateTime localTime, string propertyName)
    {
        if (timeZoneProvider.TimeZone.IsInvalidTime(localTime)
            || timeZoneProvider.TimeZone.IsAmbiguousTime(localTime))
        {
            throw new ValidationException(
            [
                new ValidationFailure(
                    propertyName,
                    $"{propertyName} is ambiguous or invalid in the configured time zone.")
            ]);
        }

        return TimeZoneInfo.ConvertTimeToUtc(localTime, timeZoneProvider.TimeZone);
    }
}