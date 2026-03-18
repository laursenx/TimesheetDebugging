using TimesheetApproval.Application.Interfaces;
using TimesheetApproval.Domain.Entities;

namespace TimesheetApproval.Infrastructure.Repositories;

public class InMemoryEmployeeRepository : IEmployeeRepository
{
    private readonly List<Employee> _employees;

    public InMemoryEmployeeRepository(IEnumerable<Employee>? employees = null)
    {
        _employees = employees?.ToList() ?? SeedData.Employees().ToList();
    }

    public Employee? GetById(Guid id) => _employees.SingleOrDefault(x => x.Id == id);
}
