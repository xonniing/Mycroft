namespace Mycroft.Server.Application.Contracts.Dashboard;

public sealed record DashboardSummaryResponse(int PendingTasksCount, int BlockedTasksCount);