using Microsoft.AspNetCore.Mvc;
using System.Runtime;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

namespace UnitConversion.API.Controllers;

/// <summary>
/// Controller for retrieving available units and conversion information
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UnitsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly ILogger<UnitsController> _logger;

    /// <summary>
    /// Initializes a new instance of the UnitsController class
    /// </summary>
    /// <param name="conversionService">The conversion service for retrieving unit information</param>
    /// <param name="logger">The logger for logging unit retrieval operations</param>
    /// <exception cref="ArgumentNullException">Thrown when conversionService or logger is null</exception>
    public UnitsController(IConversionService conversionService, ILogger<UnitsController> logger)
    {
        _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets all available units grouped by category
    /// </summary>
    /// <remarks>
    /// This endpoint returns a collection of all supported units, organized by their category.
    /// Available categories include: Length, Temperature, Weight, Volume, Area, and Speed.
    /// </remarks>
    /// <returns>List of categories with their available units</returns>
    /// <response code="200">Successfully retrieved all units, returns a collection of UnitListResponse</response>
    /// <response code="500">An internal server error occurred while retrieving units</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UnitListResponse>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<IEnumerable<UnitListResponse>> GetAllUnits()
    {
        try
        {
            var units = _conversionService.GetAllUnits();
            _logger.LogInformation("Retrieved all available units");
            return Ok(units);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving units");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while retrieving units" });
        }
    }

    /// <summary>
    /// Gets all available units for a specific category
    /// </summary>
    /// <remarks>
    /// Retrieve all units in a particular category. Valid category values are:
    /// - Length (e.g., m, km, ft, mi)
    /// - Temperature (e.g., C, F, K)
    /// - Weight (e.g., kg, g, lb, oz)
    /// - Volume (e.g., L, mL, gal_us, gal_uk)
    /// - Area (e.g., m2, km2, ft2, acre)
    /// - Speed (e.g., m/s, km/h, mph, knot)
    /// </remarks>
    /// <param name="category">Category name (case-insensitive): Length, Temperature, Weight, Volume, Area, Speed</param>
    /// <returns>List of units in the specified category</returns>
    /// <response code="200">Successfully retrieved units for the category, returns a collection of UnitInfo</response>
    /// <response code="400">Unknown or invalid category name</response>
    /// <response code="500">An internal server error occurred while retrieving units</response>
    [HttpGet("{category}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UnitInfo>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<IEnumerable<UnitInfo>> GetUnitsByCategory(string category)
    {
        try
        {
            var units = _conversionService.GetUnitsByCategory(category);
            _logger.LogInformation("Retrieved units for category: {Category}", category);
            return Ok(units);
        }
        catch (ConversionException ex)
        {
            _logger.LogWarning("Invalid category requested: {Category}", category);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving units for category: {Category}", category);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "An error occurred while retrieving units" });
        }
    }
}
