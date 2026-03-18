using TimesheetApproval.Domain.Enums;

namespace TimesheetApproval.Domain.Entities;

public class TimeEntry
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid ProjectId { get; set; }
    public DateOnly WorkDate { get; set; }
    public decimal Hours { get; set; }
    public string Description { get; set; } = string.Empty;
    public TimeEntryStatus Status { get; set; } = TimeEntryStatus.Draft;

    public void UpdateHours(decimal hours)
    {
        if (Status == TimeEntryStatus.Approved)
        {
            throw new InvalidOperationException("Approved entries cannot be modified.");
        }

        if (hours < 0)
        {
            throw new InvalidOperationException("Hours cannot be negative.");
        }

        if (hours > 24)
        {
            throw new InvalidOperationException("Hours cannot exceed 24 for a single day.");
        }

        Hours = hours;
    }
}
