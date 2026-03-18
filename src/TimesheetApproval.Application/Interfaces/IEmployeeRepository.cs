using TimesheetApproval.Domain.Entities;

namespace TimesheetApproval.Application.Interfaces;

public interface IEmployeeRepository
{
    Employee? GetById(Guid id);
}
