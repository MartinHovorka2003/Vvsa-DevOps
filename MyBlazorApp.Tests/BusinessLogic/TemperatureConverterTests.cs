using FluentAssertions;
using MyBlazorApp.BusinessLogic;
using Xunit;

namespace MyBlazorApp.Tests.BusinessLogic;

/// <summary>
/// Testy prevodu teplôt pre stránku Weather. Pri nesprávnom prevode zlyhajú.
/// </summary>
public class TemperatureConverterTests
{
    [Theory]
    [InlineData(0, "273.15")]
    [InlineData(100, "373.15")]
    [InlineData(-20, "253.15")]
    public void ToKelvin_ShouldAdd273_15(int celsius, string expectedKelvin)
    {
        // decimal nemôže byť priamo v atribúte, preto je očakávaná hodnota text.
        var expected = decimal.Parse(expectedKelvin, System.Globalization.CultureInfo.InvariantCulture);

        TemperatureConverter.ToKelvin(celsius).Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 211)]
    [InlineData(-20, -3)]
    public void ToFahrenheit_ShouldMatchOriginalFormula(int celsius, int expectedFahrenheit)
    {
        TemperatureConverter.ToFahrenheit(celsius).Should().Be(expectedFahrenheit);
    }
}
