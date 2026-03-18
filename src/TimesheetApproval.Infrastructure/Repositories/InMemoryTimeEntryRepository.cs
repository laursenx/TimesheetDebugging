using System.Globalization;
using TimesheetApproval.Application.Interfaces;
using TimesheetApproval.Domain.Entities;
using TimesheetApproval.Domain.Enums;

namespace TimesheetApproval.Infrastructure.Repositories;

public class InMemoryTimeEntryRepository : ITimeEntryRepository
{
    private readonly List<TimeEntry> _entries;
    private readonly List<Project> _projects;

    public InMemoryTimeEntryRepository(
        IEnumerable<TimeEntry>? entries = null,
        IEnumerable<Project>? projects = null
    )
    {
        _entries = entries?.ToList() ?? SeedData.TimeEntries().ToList();
        _projects = projects?.ToList() ?? SeedData.Projects().ToList();
    }

    public void Add(TimeEntry entry) => _entries.Add(entry);

    public void Update(TimeEntry entry)
    {
        var existing = _entries.Single(x => x.Id == entry.Id);
        existing.EmployeeId = entry.EmployeeId;
        existing.ProjectId = entry.ProjectId;
        existing.WorkDate = entry.WorkDate;
        existing.Hours = entry.Hours;
        existing.Description = entry.Description;
        existing.Status = entry.Status;
    }

    public TimeEntry? GetById(Guid id) => _entries.SingleOrDefault(x => x.Id == id);

    public IReadOnlyCollection<TimeEntry> GetEntriesForEmployee(Guid employeeId) =>
        _entries.Where(x => x.EmployeeId == employeeId).ToList();

    public IReadOnlyCollection<TimeEntry> GetEntriesForEmployeeAndWeek(
        Guid employeeId,
        int year,
        int weekNumber
    )
    {
        return _entries
            .Where(x =>
                x.EmployeeId == employeeId
                && ISOWeek.GetWeekOfYear(x.WorkDate.ToDateTime(TimeOnly.MinValue)) == weekNumber
                && x.WorkDate.Year == year
            )
            .ToList();
    }

    public IReadOnlyCollection<TimeEntry> GetApprovedBillableEntries(int year, int month)
    {
        var billableProjectIds = _projects.Where(p => p.IsBillable).Select(p => p.Id).ToHashSet();

        return _entries
            .Where(x =>
                x.Status == TimeEntryStatus.Approved
                && x.WorkDate.Year == year
                && x.WorkDate.Month == month
                && billableProjectIds.Contains(x.ProjectId)
            )
            .ToList();
    }
}
