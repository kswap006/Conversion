using UnitConversion.API.Models;

namespace UnitConversion.API.Services;

/// <summary>
/// Repository for managing units and conversion factors
/// </summary>
public interface IUnitRepository
{
    /// <summary>
    /// Retrieves a unit by its code
    /// </summary>
    /// <param name="unitCode">The unit code (case-insensitive)</param>
    /// <returns>The unit if found; otherwise null</returns>
    Unit? GetUnit(string unitCode);

    /// <summary>
    /// Gets all units in a specific category
    /// </summary>
    /// <param name="category">The conversion category</param>
    /// <returns>A collection of units in the specified category</returns>
    IEnumerable<Unit> GetUnitsByCategory(ConversionCategory category);

    /// <summary>
    /// Gets all available conversion categories
    /// </summary>
    /// <returns>An ordered collection of available categories</returns>
    IEnumerable<ConversionCategory> GetAvailableCategories();
}
