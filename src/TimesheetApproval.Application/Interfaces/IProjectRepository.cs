using TimesheetApproval.Domain.Entities;

namespace TimesheetApproval.Application.Interfaces;

public interface IProjectRepository
{
    Project? GetById(Guid id);
}
