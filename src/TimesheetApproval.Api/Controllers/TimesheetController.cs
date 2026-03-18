using Microsoft.AspNetCore.Mvc;
using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;

namespace TimesheetApproval.Api.Controllers;

[ApiController]
[Route("api/timesheets")]
public class TimesheetController : ControllerBase
{
    [HttpPost("entries")]
    public IActionResult CreateEntry(
        [FromServices] TimeEntryService service,
        [FromBody] CreateTimeEntryRequest request
    )
    {
        var entry = service.Create(
            request.EmployeeId,
            request.ProjectId,
            request.WorkDate,
            request.Hours,
            request.Description
        );
        return Ok(entry);
    }

    [HttpPut("entries/{entryId:guid}/hours")]
    public IActionResult UpdateHours(
        [FromServices] TimeEntryService service,
        Guid entryId,
        [FromBody] UpdateHoursRequest request
    )
    {
        service.UpdateHours(entryId, request.Hours);
        return NoContent();
    }

    [HttpPost("{employeeId:guid}/{year:int}/{weekNumber:int}/approve")]
    public IActionResult ApproveWeek(
        [FromServices] ApprovalService service,
        Guid employeeId,
        int year,
        int weekNumber
    )
    {
        return Ok(service.ApproveWeek(employeeId, year, weekNumber));
    }

    [HttpGet("reports/{year:int}/{month:int}/billable-hours")]
    public IActionResult GetBillableHours(
        [FromServices] ReportingService service,
        int year,
        int month
    )
    {
        return Ok(service.GetApprovedBillableHoursForMonth(year, month));
    }

    [HttpGet("reports/{employeeId:guid}/{year:int}/{weekNumber:int}/overtime")]
    public IActionResult GetOvertime(
        [FromServices] ReportingService service,
        Guid employeeId,
        int year,
        int weekNumber
    )
    {
        return Ok(service.GetOvertimeHours(employeeId, year, weekNumber));
    }
}

public record CreateTimeEntryRequest(
    Guid EmployeeId,
    Guid ProjectId,
    DateOnly WorkDate,
    decimal Hours,
    string Description
);

public record UpdateHoursRequest(decimal Hours);
