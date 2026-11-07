using Mycroft.Server.Domain.Entities.CrossCutting;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Infrastructure.Persistence.Repositories.CrossCutting;

internal sealed class ActivityFeedRepository(MycroftDbContext dbContext) : IActivityFeedRepository
{
    /// <inheritdoc />
    public void Append(ActivityFeedEvent activityFeedEvent)
    {
        ArgumentNullException.ThrowIfNull(activityFeedEvent);
        dbContext.ActivityFeedEvents.Add(activityFeedEvent);
    }
}