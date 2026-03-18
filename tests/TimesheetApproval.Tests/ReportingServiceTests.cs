using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;
using Xunit;

namespace TimesheetApproval.Tests;

public class ReportingServiceTests
{
    [Fact]
    public void Billable_report_should_exclude_internal_projects()
    {
        var service = new ReportingService(new InMemoryTimeEntryRepository());

        var result = service.GetApprovedBillableHoursForMonth(2026, 5);

        // Approved billable hours in May: Entry4(10) + Entry5(10) + Entry6(20) = 40
        Assert.Equal(40m, result);
    }

    [Fact]
    public void Weekly_overtime_should_be_calculated_from_total_hours()
    {
        var service = new ReportingService(new InMemoryTimeEntryRepository());

        // Bo in ISO week 19: 10 + 10 + 20 = 40. Overtime = 40 - 37 = 3
        var overtime = service.GetOvertimeHours(SeedData.Ids.EmployeeBo, 2026, 19);

        Assert.Equal(3m, overtime);
    }

    [Fact]
    public void No_overtime_when_hours_are_under_37()
    {
        var service = new ReportingService(new InMemoryTimeEntryRepository());

        // Anna in week 18: 7.5 + 8 + 4 = 19.5 hours, no overtime
        var overtime = service.GetOvertimeHours(SeedData.Ids.EmployeeAnna, 2026, 18);

        Assert.Equal(0m, overtime);
    }
}
