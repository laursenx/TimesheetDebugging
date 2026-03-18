using TimesheetApproval.Application.Services;
using Xunit;

namespace TimesheetApproval.Tests;

public class WeekCalculatorTests
{
    [Fact]
    public void Dates_across_month_boundary_should_be_in_same_week()
    {
        var calculator = new WeekCalculator();

        var april30 = new DateOnly(2026, 4, 30);
        var may1 = new DateOnly(2026, 5, 1);

        Assert.Equal(calculator.GetWeekNumber(april30), calculator.GetWeekNumber(may1));
    }

    [Fact]
    public void ISO_week_number_should_be_correct_for_known_dates()
    {
        var calculator = new WeekCalculator();

        Assert.Equal(18, calculator.GetWeekNumber(new DateOnly(2026, 4, 30)));
        Assert.Equal(18, calculator.GetWeekNumber(new DateOnly(2026, 5, 1)));
        Assert.Equal(19, calculator.GetWeekNumber(new DateOnly(2026, 5, 4)));
    }
}
