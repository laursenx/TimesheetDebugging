using TimesheetApproval.Application.Interfaces;
using TimesheetApproval.Domain.Entities;
using TimesheetApproval.Domain.Enums;

namespace TimesheetApproval.Application.Services;

public class ApprovalService
{
    private readonly ITimeEntryRepository _timeEntryRepository;

    public ApprovalService(ITimeEntryRepository timeEntryRepository)
    {
        _timeEntryRepository = timeEntryRepository;
    }

    public WeeklyTimesheet ApproveWeek(Guid employeeId, int year, int weekNumber)
    {
        var entries = _timeEntryRepository.GetEntriesForEmployeeAndWeek(
            employeeId,
            year,
            weekNumber
        );

        var timesheet = new WeeklyTimesheet
        {
            EmployeeId = employeeId,
            Year = year,
            WeekNumber = weekNumber,
            TotalHours = entries.Sum(e => e.Hours),
        };

        foreach (var entry in entries)
        {
            entry.Status = TimeEntryStatus.Approved;
            _timeEntryRepository.Update(entry);
        }

        timesheet.Approve();
        return timesheet;
    }
}
