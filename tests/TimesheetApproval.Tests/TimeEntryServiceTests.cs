using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;
using Xunit;

namespace TimesheetApproval.Tests;

public class TimeEntryServiceTests
{
    [Fact]
    public void Inaktiv_medarbejder_maa_ikke_oprette_tidsregistrering()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository());

        Assert.ThrowsAny<Exception>(() =>
            service.Create(
                SeedData.Ids.EmployeeClaraInactive,
                SeedData.Ids.ProjectClientA,
                new DateOnly(2026, 5, 7),
                7.5m,
                "Implementation"));
    }

    [Fact]
    public void Godkendt_registrering_maa_ikke_aendres()
    {
        var repository = new InMemoryTimeEntryRepository();
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            repository);

        Assert.ThrowsAny<Exception>(() => service.UpdateHours(SeedData.Ids.Entry4, 8m));
    }

    [Fact]
    public void Negative_timer_afvises()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository());

        Assert.ThrowsAny<Exception>(() =>
            service.Create(
                SeedData.Ids.EmployeeAnna,
                SeedData.Ids.ProjectClientA,
                new DateOnly(2026, 5, 7),
                -1m,
                "Ugyldig"));
    }

    [Fact]
    public void Timer_over_24_afvises()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository());

        Assert.ThrowsAny<Exception>(() =>
            service.Create(
                SeedData.Ids.EmployeeAnna,
                SeedData.Ids.ProjectClientA,
                new DateOnly(2026, 5, 7),
                25m,
                "For mange timer"));
    }

    [Fact]
    public void Aktiv_medarbejder_kan_oprette_tidsregistrering()
    {
        var service = new TimeEntryService(
            new InMemoryEmployeeRepository(),
            new InMemoryProjectRepository(),
            new InMemoryTimeEntryRepository());

        var entry = service.Create(
            SeedData.Ids.EmployeeAnna,
            SeedData.Ids.ProjectClientA,
            new DateOnly(2026, 5, 7),
            7.5m,
            "Ny opgave");

        Assert.Equal(7.5m, entry.Hours);
    }
}
