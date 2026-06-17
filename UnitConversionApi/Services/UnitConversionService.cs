using UnitConversionApi.Converters;
using UnitConversionApi.Models;

namespace UnitConversionApi.Services;

public interface IUnitConversionService
{
    /// <summary>
    /// Converts <paramref name="value"/> from <paramref name="fromUnit"/> to <paramref name="toUnit"/>.
    /// </summary>
    /// <returns>A successful <see cref="ConversionResult"/> or throws <see cref="ConversionException"/>.</returns>
    ConversionResult Convert(double value, string fromUnit, string toUnit);

    /// <summary>Returns metadata for every registered unit.</summary>
    IEnumerable<UnitInfo> GetSupportedUnits(string? category = null);
}

/// <summary>
/// Thrown when a conversion request cannot be fulfilled.
/// </summary>
public class ConversionException(string message) : Exception(message);

public class UnitConversionService : IUnitConversionService
{
    public ConversionResult Convert(double value, string fromUnit, string toUnit)
    {
        var from = UnitRegistry.Find(fromUnit)
            ?? throw new ConversionException($"Unknown unit: '{fromUnit}'");

        var to = UnitRegistry.Find(toUnit)
            ?? throw new ConversionException($"Unknown unit: '{toUnit}'");

        if (from.Category != to.Category)
            throw new ConversionException(
                $"Cannot convert between '{from.Name}' ({from.Category}) and '{to.Name}' ({to.Category}). " +
                "Units must belong to the same category.");

        double baseValue = from.ToBase is not null
            ? from.ToBase(value)
            : value * from.Factor + from.Offset;

        double result = to.FromBase is not null
            ? to.FromBase(baseValue)
            : (baseValue - to.Offset) / to.Factor;

        return new ConversionResult
        {
            InputValue  = value,
            FromUnit    = from.Name,
            ToUnit      = to.Name,
            OutputValue = Math.Round(result, 10),   // preserve precision; callers can round further
            Category    = from.Category
        };
    }

    public IEnumerable<UnitInfo> GetSupportedUnits(string? category = null)
    {
        var units = UnitRegistry.All.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
            units = units.Where(u => u.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        return units.Select(u => new UnitInfo
        {
            Name     = u.Name,
            Aliases  = u.Aliases,
            Category = u.Category
        });
    }
}
