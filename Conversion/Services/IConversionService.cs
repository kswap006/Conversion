using UnitConversion.API.Models;

namespace UnitConversion.API.Services;

/// <summary>
/// Service for performing unit conversions
/// </summary>
public interface IConversionService
{
    /// <summary>
    /// Converts a value from one unit to another within the same category
    /// </summary>
    /// <param name="request">The conversion request containing the value and units</param>
    /// <returns>The conversion result with the converted value</returns>
    /// <exception cref="ConversionException">Thrown when units are invalid or incompatible</exception>
    ConversionResponse Convert(ConversionRequest request);

    /// <summary>
    /// Gets all available units grouped by category
    /// </summary>
    /// <returns>A collection of unit list responses, one for each category</returns>
    IEnumerable<UnitListResponse> GetAllUnits();

    /// <summary>
    /// Gets all available units for a specific category
    /// </summary>
    /// <param name="category">The category name</param>
    /// <returns>A collection of units in the specified category</returns>
    /// <exception cref="ConversionException">Thrown when the category is unknown</exception>
    IEnumerable<UnitInfo> GetUnitsByCategory(string category);
}
