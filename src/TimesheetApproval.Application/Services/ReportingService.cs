using TimesheetApproval.Application.Interfaces;

namespace TimesheetApproval.Application.Services;

public class ReportingService
{
    private readonly ITimeEntryRepository _timeEntryRepository;

    public ReportingService(ITimeEntryRepository timeEntryRepository)
    {
        _timeEntryRepository = timeEntryRepository;
    }

    public decimal GetApprovedBillableHoursForMonth(int year, int month)
    {
        var entries = _timeEntryRepository.GetApprovedBillableEntries(year, month);
        return entries.Sum(x => x.Hours);
    }

    public decimal GetOvertimeHours(Guid employeeId, int year, int weekNumber)
    {
        var entries = _timeEntryRepository.GetEntriesForEmployeeAndWeek(
            employeeId,
            year,
            weekNumber
        );

        var totalHours = entries.Sum(e => e.Hours);
        return Math.Max(0, totalHours - 37);
    }
}
