using Mycroft.Server.Domain.Entities.CrossCutting;

namespace Mycroft.Server.Domain.Repositories;

public interface IActivityFeedRepository
{
    /// <summary>
    /// Stages an event for append in the current EF Core unit of work.
    /// </summary>
    /// <param name="activityFeedEvent">The immutable event to append.</param>
    void Append(ActivityFeedEvent activityFeedEvent);
}