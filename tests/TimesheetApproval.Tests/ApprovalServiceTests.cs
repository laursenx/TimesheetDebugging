using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;
using Xunit;

namespace TimesheetApproval.Tests;

public class ApprovalServiceTests
{
    [Fact]
    public void Approving_a_week_should_sum_hours_not_count_entries()
    {
        var repository = new InMemoryTimeEntryRepository();
        var service = new ApprovalService(repository);

        var weekNumber = 18; // ISO week 18: April 30 - May 2, 2026
        var timesheet = service.ApproveWeek(SeedData.Ids.EmployeeAnna, 2026, weekNumber);

        Assert.Equal(19.5m, timesheet.TotalHours);
    }

    [Fact]
    public void Empty_week_should_not_be_approvable()
    {
        var repository = new InMemoryTimeEntryRepository();
        var service = new ApprovalService(repository);

        Assert.ThrowsAny<Exception>(() => service.ApproveWeek(SeedData.Ids.EmployeeAnna, 2026, 99));
    }
}
