using TimesheetApproval.Domain.Entities;

namespace TimesheetApproval.Application.Interfaces;

public interface ITimeEntryRepository
{
    void Add(TimeEntry entry);
    void Update(TimeEntry entry);
    TimeEntry? GetById(Guid id);
    IReadOnlyCollection<TimeEntry> GetEntriesForEmployee(Guid employeeId);
    IReadOnlyCollection<TimeEntry> GetEntriesForEmployeeAndWeek(
        Guid employeeId,
        int year,
        int weekNumber
    );
    IReadOnlyCollection<TimeEntry> GetApprovedBillableEntries(int year, int month);
}
