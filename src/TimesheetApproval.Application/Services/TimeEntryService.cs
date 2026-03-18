using TimesheetApproval.Application.Interfaces;
using TimesheetApproval.Domain.Entities;
using TimesheetApproval.Domain.Enums;

namespace TimesheetApproval.Application.Services;

public class TimeEntryService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ITimeEntryRepository _timeEntryRepository;

    public TimeEntryService(
        IEmployeeRepository employeeRepository,
        IProjectRepository projectRepository,
        ITimeEntryRepository timeEntryRepository
    )
    {
        _employeeRepository = employeeRepository;
        _projectRepository = projectRepository;
        _timeEntryRepository = timeEntryRepository;
    }

    public TimeEntry Create(
        Guid employeeId,
        Guid projectId,
        DateOnly workDate,
        decimal hours,
        string description
    )
    {
        var employee =
            _employeeRepository.GetById(employeeId)
            ?? throw new InvalidOperationException("Employee not found.");

        var project =
            _projectRepository.GetById(projectId)
            ?? throw new InvalidOperationException("Project not found.");

        if (!employee.IsActive)
            throw new InvalidOperationException("Inactive employees cannot register time.");
        var entry = new TimeEntry
        {
            Id = Guid.NewGuid(),
            EmployeeId = employee.Id,
            ProjectId = projectId,
            WorkDate = workDate,
            Description = description,
            Status = TimeEntryStatus.Submitted,
        };

        entry.UpdateHours(hours);
        _timeEntryRepository.Add(entry);
        return entry;
    }

    public void UpdateHours(Guid entryId, decimal hours)
    {
        var entry =
            _timeEntryRepository.GetById(entryId)
            ?? throw new InvalidOperationException("Time entry not found.");

        entry.UpdateHours(hours);
        _timeEntryRepository.Update(entry);
    }
}
