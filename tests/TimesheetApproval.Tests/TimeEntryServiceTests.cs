using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;
using Xunit;

namespace TimesheetApproval.Tests;

public class TimeEntryServiceTests
{
    [Fact]
    public void Inactive_employee_should_not_be_able_to_create_entry()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository()
        );

        Assert.ThrowsAny<Exception>(() =>
            service.Create(
                SeedData.Ids.EmployeeClaraInactive,
                SeedData.Ids.ProjectClientA,
                new DateOnly(2026, 5, 7),
                7.5m,
                "Implementation"
            )
        );
    }

    [Fact]
    public void Approved_entry_should_not_be_editable()
    {
        var repository = new InMemoryTimeEntryRepository();
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            repository
        );

        Assert.ThrowsAny<Exception>(() => service.UpdateHours(SeedData.Ids.Entry4, 8m));
    }

    [Fact]
    public void Negative_hours_should_be_rejected()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository()
        );

        Assert.ThrowsAny<Exception>(() =>
            service.Create(
                SeedData.Ids.EmployeeAnna,
                SeedData.Ids.ProjectClientA,
                new DateOnly(2026, 5, 7),
                -1m,
                "Invalid"
            )
        );
    }

    [Fact]
    public void Hours_over_24_should_be_rejected()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository()
        );

        Assert.ThrowsAny<Exception>(() =>
            service.Create(
                SeedData.Ids.EmployeeAnna,
                SeedData.Ids.ProjectClientA,
                new DateOnly(2026, 5, 7),
                25m,
                "Too many hours"
            )
        );
    }

    [Fact]
    public void Active_employee_can_create_entry()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository()
        );

        var entry = service.Create(
            SeedData.Ids.EmployeeAnna,
            SeedData.Ids.ProjectClientA,
            new DateOnly(2026, 5, 7),
            7.5m,
            "New task"
        );

        Assert.Equal(7.5m, entry.Hours);
    }
}
