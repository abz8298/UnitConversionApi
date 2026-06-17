using System.ComponentModel.DataAnnotations;

namespace UnitConversionApi.Models;

/// <summary>
/// Request model for a unit conversion.
/// </summary>
public class ConversionRequest
{
    /// <summary>
    /// The numeric value to convert.
    /// </summary>
    [Required]
    public double Value { get; set; }

    /// <summary>
    /// The unit to convert from (e.g., "meters", "celsius", "kg").
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string FromUnit { get; set; } = string.Empty;

    /// <summary>
    /// The unit to convert to (e.g., "feet", "fahrenheit", "lbs").
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string ToUnit { get; set; } = string.Empty;
}

/// <summary>
/// Successful conversion result.
/// </summary>
public class ConversionResult
{
    /// <summary>Original input value.</summary>
    public double InputValue { get; set; }

    /// <summary>Source unit (normalized).</summary>
    public string FromUnit { get; set; } = string.Empty;

    /// <summary>Target unit (normalized).</summary>
    public string ToUnit { get; set; } = string.Empty;

    /// <summary>Converted output value.</summary>
    public double OutputValue { get; set; }

    /// <summary>Measurement category (e.g., Length, Temperature).</summary>
    public string Category { get; set; } = string.Empty;
}

/// <summary>
/// Error response returned when conversion fails.
/// </summary>
public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
    public string? Detail { get; set; }
}

/// <summary>
/// Metadata for a supported unit.
/// </summary>
public class UnitInfo
{
    public string Name { get; set; } = string.Empty;
    public IEnumerable<string> Aliases { get; set; } = Enumerable.Empty<string>();
    public string Category { get; set; } = string.Empty;
}
