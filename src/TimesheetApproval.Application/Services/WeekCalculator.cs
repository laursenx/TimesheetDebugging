using System.Globalization;

namespace TimesheetApproval.Application.Services;

public class WeekCalculator
{
    public int GetWeekNumber(DateOnly date)
    {
        return ISOWeek.GetWeekOfYear(date.ToDateTime(TimeOnly.MinValue));
    }
}
