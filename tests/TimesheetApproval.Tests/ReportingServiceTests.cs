using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;
using Xunit;

namespace TimesheetApproval.Tests;

public class ReportingServiceTests
{
    [Fact]
    public void Fakturerbar_rapport_skal_ekskludere_interne_projekter()
    {
        var service = new ReportingService(new InMemoryTimeEntryRepository());

        var result = service.GetApprovedBillableHoursForMonth(2026, 5);

        // Godkendte fakturerbare timer i maj: Entry4(10) + Entry5(10) + Entry6(20) = 40
        Assert.Equal(40m, result);
    }

    [Fact]
    public void Ugentlig_overtid_skal_beregnes_fra_samlet_ugetimer()
    {
        var service = new ReportingService(new InMemoryTimeEntryRepository());

        // Bo's timer i ISO uge 19: 10 + 10 + 20 = 40. Overtid = 40 - 37 = 3
        var overtime = service.GetOvertimeHours(SeedData.Ids.EmployeeBo, 2026, 19);

        Assert.Equal(3m, overtime);
    }

    [Fact]
    public void Ingen_overtid_naar_timer_er_under_37()
    {
        var service = new ReportingService(new InMemoryTimeEntryRepository());

        // Anna i uge 18: 7.5 + 8 + 4 = 19.5 timer, ingen overtid
        var overtime = service.GetOvertimeHours(SeedData.Ids.EmployeeAnna, 2026, 18);

        Assert.Equal(0m, overtime);
    }
}
