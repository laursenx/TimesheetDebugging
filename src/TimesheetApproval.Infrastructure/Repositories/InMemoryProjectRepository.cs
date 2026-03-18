using TimesheetApproval.Application.Interfaces;
using TimesheetApproval.Domain.Entities;

namespace TimesheetApproval.Infrastructure.Repositories;

public class InMemoryProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects;

    public InMemoryProjectRepository(IEnumerable<Project>? projects = null)
    {
        _projects = projects?.ToList() ?? SeedData.Projects().ToList();
    }

    public Project? GetById(Guid id) => _projects.SingleOrDefault(x => x.Id == id);
}
