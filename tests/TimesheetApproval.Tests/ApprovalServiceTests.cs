using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;
using Xunit;

namespace TimesheetApproval.Tests;

public class ApprovalServiceTests
{
    [Fact]
    public void Godkendelse_af_uge_skal_summere_timer_ikke_antal_registreringer()
    {
        var repository = new InMemoryTimeEntryRepository();
        var service = new ApprovalService(repository);

        var weekNumber = 18; // ISO uge 18: 30. april – 2. maj 2026
        var timesheet = service.ApproveWeek(SeedData.Ids.EmployeeAnna, 2026, weekNumber);

        Assert.Equal(19.5m, timesheet.TotalHours);
    }

    [Fact]
    public void Tom_uge_maa_ikke_godkendes()
    {
        var repository = new InMemoryTimeEntryRepository();
        var service = new ApprovalService(repository);

        Assert.ThrowsAny<Exception>(() => service.ApproveWeek(SeedData.Ids.EmployeeAnna, 2026, 99));
    }
}
