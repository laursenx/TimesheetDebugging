using TimesheetApproval.Application.Services;
using Xunit;

namespace TimesheetApproval.Tests;

public class WeekCalculatorTests
{
    [Fact]
    public void Datoer_paa_tvaers_af_maanedsskifte_skal_vaere_i_samme_arbejdsuge()
    {
        var calculator = new WeekCalculator();

        var april30 = new DateOnly(2026, 4, 30);
        var may1 = new DateOnly(2026, 5, 1);

        Assert.Equal(calculator.GetWeekNumber(april30), calculator.GetWeekNumber(may1));
    }

    [Fact]
    public void ISO_ugenummer_skal_beregnes_korrekt_for_kendte_datoer()
    {
        var calculator = new WeekCalculator();

        Assert.Equal(18, calculator.GetWeekNumber(new DateOnly(2026, 4, 30)));
        Assert.Equal(18, calculator.GetWeekNumber(new DateOnly(2026, 5, 1)));
        Assert.Equal(19, calculator.GetWeekNumber(new DateOnly(2026, 5, 4)));
    }
}
