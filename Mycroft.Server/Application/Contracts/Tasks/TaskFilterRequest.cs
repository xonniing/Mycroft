namespace Mycroft.Server.Application.Contracts.Tasks;

public sealed class TaskFilterRequest
{
    public const string TITLE_SORT = "title";
    public const string STATUS_SORT = "status";
    public const string ESTIMATED_HOURS_SORT = "estimatedHours";
    public const string DUE_DATE_SORT = "dueDate";

    public string? Status { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? ProjectId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string SortBy { get; set; } = TITLE_SORT;
    public string SortDirection { get; set; } = "asc";
}