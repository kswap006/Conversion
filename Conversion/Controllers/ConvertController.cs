using Microsoft.AspNetCore.Mvc;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

namespace UnitConversion.API.Controllers;

/// <summary>
/// Controller for unit conversion operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConvertController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly ILogger<ConvertController> _logger;

    /// <summary>
    /// Initializes a new instance of the ConvertController class
    /// </summary>
    /// <param name="conversionService">The conversion service for performing conversions</param>
    /// <param name="logger">The logger for logging conversion operations</param>
    /// <exception cref="ArgumentNullException">Thrown when conversionService or logger is null</exception>
    public ConvertController(IConversionService conversionService, ILogger<ConvertController> logger)
    {
        _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Converts a value from one unit to another within the same category
    /// </summary>
    /// <remarks>
    /// This endpoint accepts a POST request with a ConversionRequest body containing:
    /// - Value: The numerical value to convert
    /// - FromUnit: The source unit code (e.g., "m", "km", "ft")
    /// - ToUnit: The target unit code (e.g., "m", "km", "ft")
    /// 
    /// The units must be in the same category (e.g., you cannot convert length to temperature)
    /// </remarks>
    /// <param name="request">Conversion request containing value, from unit, and to unit</param>
    /// <returns>Conversion result with the converted value and category information</returns>
    /// <response code="200">Conversion successful, returns the ConversionResponse</response>
    /// <response code="400">Invalid request, unknown units, or incompatible unit categories</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConversionResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResponse> Convert([FromBody] ConversionRequest request)
    {
        try
        {
            var result = _conversionService.Convert(request);
            _logger.LogInformation(
                "Converted {Value} from {FromUnit} to {ToUnit}: {Result}",
                request.Value, request.FromUnit, request.ToUnit, result.Result);
            return Ok(result);
        }
        catch (ConversionException ex)
        {
            _logger.LogWarning("Conversion error: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during conversion");
            return BadRequest(new { error = "An unexpected error occurred" });
        }
    }
}
