namespace Mycroft.Server.Application.Contracts.Calendar;

public sealed class CalendarTasksRequest
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Status { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? ProjectId { get; set; }
}