using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionController(IUnitConversionService conversionService) : ControllerBase
{
    private readonly IUnitConversionService _conversionService = conversionService;

    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <remarks>
    /// Both unit names and common aliases are accepted (case-insensitive).
    /// 
    /// Example request:
    /// 
    ///     POST /api/conversion
    ///     {
    ///         "value": 100,
    ///         "fromUnit": "celsius",
    ///         "toUnit": "fahrenheit"
    ///     }
    /// 
    /// </remarks>
    /// <response code="200">Conversion succeeded.</response>
    /// <response code="400">Invalid input or incompatible units.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ErrorResponse
            {
                Error  = "Invalid request",
                Detail = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage))
            });

        try
        {
            var result = _conversionService.Convert(request.Value, request.FromUnit, request.ToUnit);
            return Ok(result);
        }
        catch (ConversionException ex)
        {
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
    }

    /// <summary>
    /// Lists all supported units, optionally filtered by category.
    /// </summary>
    /// <param name="category">Optional filter (e.g., Length, Temperature, Weight, Volume, Speed).</param>
    /// <response code="200">List of supported units.</response>
    [HttpGet("units")]
    [ProducesResponseType(typeof(IEnumerable<UnitInfo>), StatusCodes.Status200OK)]
    public IActionResult GetUnits([FromQuery] string? category = null)
    {
        var units = _conversionService.GetSupportedUnits(category);
        return Ok(units);
    }

    /// <summary>
    /// Returns a list of distinct measurement categories.
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public IActionResult GetCategories()
    {
        var categories = _conversionService
            .GetSupportedUnits()
            .Select(u => u.Category)
            .Distinct()
            .OrderBy(c => c);

        return Ok(categories);
    }
}
