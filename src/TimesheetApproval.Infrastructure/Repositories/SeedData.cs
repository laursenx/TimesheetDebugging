using TimesheetApproval.Domain.Entities;
using TimesheetApproval.Domain.Enums;

namespace TimesheetApproval.Infrastructure.Repositories;

public static class SeedData
{
    public static class Ids
    {
        public static readonly Guid EmployeeAnna = Guid.Parse(
            "11111111-1111-1111-1111-111111111111"
        );
        public static readonly Guid EmployeeBo = Guid.Parse("22222222-2222-2222-2222-222222222222");
        public static readonly Guid EmployeeClaraInactive = Guid.Parse(
            "33333333-3333-3333-3333-333333333333"
        );

        public static readonly Guid ProjectClientA = Guid.Parse(
            "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"
        );
        public static readonly Guid ProjectInternal = Guid.Parse(
            "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"
        );
        public static readonly Guid ProjectSupport = Guid.Parse(
            "cccccccc-cccc-cccc-cccc-cccccccccccc"
        );

        public static readonly Guid Entry1 = Guid.Parse("10000000-0000-0000-0000-000000000001");
        public static readonly Guid Entry2 = Guid.Parse("10000000-0000-0000-0000-000000000002");
        public static readonly Guid Entry3 = Guid.Parse("10000000-0000-0000-0000-000000000003");
        public static readonly Guid Entry4 = Guid.Parse("10000000-0000-0000-0000-000000000004");
        public static readonly Guid Entry5 = Guid.Parse("10000000-0000-0000-0000-000000000005");
        public static readonly Guid Entry6 = Guid.Parse("10000000-0000-0000-0000-000000000006");
    }

    public static IEnumerable<Employee> Employees() =>
        [
            new Employee
            {
                Id = Ids.EmployeeAnna,
                Name = "Anna Jensen",
                HourlyRate = 350m,
                IsActive = true,
            },
            new Employee
            {
                Id = Ids.EmployeeBo,
                Name = "Bo Nielsen",
                HourlyRate = 420m,
                IsActive = true,
            },
            new Employee
            {
                Id = Ids.EmployeeClaraInactive,
                Name = "Clara Hansen",
                HourlyRate = 310m,
                IsActive = false,
            },
        ];

    public static IEnumerable<Project> Projects() =>
        [
            new Project
            {
                Id = Ids.ProjectClientA,
                Name = "Client A Implementation",
                IsBillable = true,
            },
            new Project
            {
                Id = Ids.ProjectInternal,
                Name = "Internal Training",
                IsBillable = false,
            },
            new Project
            {
                Id = Ids.ProjectSupport,
                Name = "Support Agreement",
                IsBillable = true,
            },
        ];

    public static IEnumerable<TimeEntry> TimeEntries() =>
        [
            // Week spanning month change in Danish work context.
            new TimeEntry
            {
                Id = Ids.Entry1,
                EmployeeId = Ids.EmployeeAnna,
                ProjectId = Ids.ProjectClientA,
                WorkDate = new DateOnly(2026, 4, 30),
                Hours = 7.5m,
                Description = "API work",
                Status = TimeEntryStatus.Submitted,
            },
            new TimeEntry
            {
                Id = Ids.Entry2,
                EmployeeId = Ids.EmployeeAnna,
                ProjectId = Ids.ProjectClientA,
                WorkDate = new DateOnly(2026, 5, 1),
                Hours = 8m,
                Description = "Bugfixes",
                Status = TimeEntryStatus.Submitted,
            },
            new TimeEntry
            {
                Id = Ids.Entry3,
                EmployeeId = Ids.EmployeeAnna,
                ProjectId = Ids.ProjectInternal,
                WorkDate = new DateOnly(2026, 5, 2),
                Hours = 4m,
                Description = "Internal workshop",
                Status = TimeEntryStatus.Approved,
            },
            new TimeEntry
            {
                Id = Ids.Entry4,
                EmployeeId = Ids.EmployeeBo,
                ProjectId = Ids.ProjectSupport,
                WorkDate = new DateOnly(2026, 5, 4),
                Hours = 10m,
                Description = "Support shift",
                Status = TimeEntryStatus.Approved,
            },
            new TimeEntry
            {
                Id = Ids.Entry5,
                EmployeeId = Ids.EmployeeBo,
                ProjectId = Ids.ProjectSupport,
                WorkDate = new DateOnly(2026, 5, 5),
                Hours = 10m,
                Description = "Support shift",
                Status = TimeEntryStatus.Approved,
            },
            new TimeEntry
            {
                Id = Ids.Entry6,
                EmployeeId = Ids.EmployeeBo,
                ProjectId = Ids.ProjectSupport,
                WorkDate = new DateOnly(2026, 5, 6),
                Hours = 20m,
                Description = "Release support",
                Status = TimeEntryStatus.Approved,
            },
        ];
}
