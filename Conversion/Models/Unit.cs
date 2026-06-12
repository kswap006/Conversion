namespace UnitConversion.API.Models;

/// <summary>
/// Represents a unit of measurement
/// </summary>
public class Unit
{
    /// <summary>
    /// Gets or sets the unit code (e.g., "m", "km", "ft")
    /// </summary>
    public required string Code { get; set; }

    /// <summary>
    /// Gets or sets the full name of the unit (e.g., "Meter", "Kilometer", "Foot")
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the symbol representation of the unit (e.g., "m", "km", "ft")
    /// </summary>
    public required string Symbol { get; set; }

    /// <summary>
    /// Gets or sets the category this unit belongs to
    /// </summary>
    public required ConversionCategory Category { get; set; }

    /// <summary>
    /// Gets or sets the conversion factor relative to the base unit in this category
    /// </summary>
    public required decimal ConversionFactor { get; set; }
}
