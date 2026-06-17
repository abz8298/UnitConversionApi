using FluentAssertions;
using UnitConversionApi.Services;

namespace UnitConversionApi.Tests;

public class UnitConversionServiceTests
{
    private readonly UnitConversionService _sut = new();

    // ── Length ───────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,    "meter",     "foot",       3.28083989501)]
    [InlineData(1,    "kilometer", "mile",        0.621371192237)]
    [InlineData(100,  "cm",        "inch",       39.3700787402)]
    [InlineData(1,    "mile",      "km",          1.609344)]
    [InlineData(1,    "yard",      "feet",        3.0)]
    public void Length_Conversions_AreAccurate(double value, string from, string to, double expected)
    {
        var result = _sut.Convert(value, from, to);
        result.OutputValue.Should().BeApproximately(expected, precision: 1e-6);
        result.Category.Should().Be("Length");
    }

    // ── Temperature ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData(0,    "celsius",    "fahrenheit",  32.0)]
    [InlineData(100,  "celsius",    "fahrenheit", 212.0)]
    [InlineData(0,    "celsius",    "kelvin",     273.15)]
    [InlineData(32,   "fahrenheit", "celsius",      0.0)]
    [InlineData(212,  "fahrenheit", "celsius",    100.0)]
    [InlineData(273.15, "kelvin",   "celsius",      0.0)]
    [InlineData(-40,  "celsius",    "fahrenheit",  -40.0)]  // same value in both scales
    public void Temperature_Conversions_AreAccurate(double value, string from, string to, double expected)
    {
        var result = _sut.Convert(value, from, to);
        result.OutputValue.Should().BeApproximately(expected, precision: 1e-6);
        result.Category.Should().Be("Temperature");
    }

    // ── Weight ───────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1,   "kilogram", "pound",    2.20462262185)]
    [InlineData(1,   "pound",    "kg",       0.45359237)]
    [InlineData(1,   "ton",      "kg",    1000.0)]
    [InlineData(16,  "ounce",    "pound",    1.0)]
    public void Weight_Conversions_AreAccurate(double value, string from, string to, double expected)
    {
        var result = _sut.Convert(value, from, to);
        result.OutputValue.Should().BeApproximately(expected, precision: 1e-6);
        result.Category.Should().Be("Weight");
    }

    // ── Aliases & case-insensitivity ─────────────────────────────────────────

    [Theory]
    [InlineData("KG",       "LBS")]
    [InlineData("Celsius",  "FAHRENHEIT")]
    [InlineData("METERS",   "Feet")]
    [InlineData("m",        "km")]
    public void Aliases_AreResolved_CaseInsensitively(string from, string to)
    {
        var act = () => _sut.Convert(1, from, to);
        act.Should().NotThrow();
    }

    // ── Error cases ──────────────────────────────────────────────────────────

    [Fact]
    public void UnknownUnit_Throws_ConversionException()
    {
        var act = () => _sut.Convert(1, "parsecs", "meter");
        act.Should().Throw<ConversionException>().WithMessage("*parsecs*");
    }

    [Fact]
    public void IncompatibleCategories_Throws_ConversionException()
    {
        var act = () => _sut.Convert(1, "meter", "kilogram");
        act.Should().Throw<ConversionException>().WithMessage("*category*");
    }

    [Fact]
    public void SameUnit_ReturnsIdenticalValue()
    {
        var result = _sut.Convert(42, "meter", "meter");
        result.OutputValue.Should().Be(42);
    }

    // ── Supported units listing ───────────────────────────────────────────────

    [Fact]
    public void GetSupportedUnits_ReturnsAll_WhenNoCategoryFilter()
    {
        var units = _sut.GetSupportedUnits().ToList();
        units.Should().NotBeEmpty();
    }

    [Fact]
    public void GetSupportedUnits_FiltersCorrectly_ByCategory()
    {
        var temperatureUnits = _sut.GetSupportedUnits("Temperature").ToList();
        temperatureUnits.Should().OnlyContain(u => u.Category == "Temperature");
        temperatureUnits.Should().HaveCountGreaterThan(0);
    }
}
