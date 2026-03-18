using TimesheetApproval.Domain.Enums;

namespace TimesheetApproval.Domain.Entities;

public class WeeklyTimesheet
{
    public Guid EmployeeId { get; set; }
    public int Year { get; set; }
    public int WeekNumber { get; set; }
    public TimesheetStatus Status { get; set; } = TimesheetStatus.Draft;
    public decimal TotalHours { get; set; }

    public void Approve()
    {
        if (TotalHours <= 0)
        {
            throw new InvalidOperationException("Cannot approve a week with no hours.");
        }
        Status = TimesheetStatus.Approved;
    }
}
