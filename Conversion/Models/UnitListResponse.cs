namespace UnitConversion.API.Models;

/// <summary>
/// Response model for listing available units
/// </summary>
public class UnitListResponse
{
    /// <summary>
    /// Gets or sets the category name
    /// </summary>
    public required string Category { get; set; }

    /// <summary>
    /// Gets or sets the collection of units in this category
    /// </summary>
    public required IEnumerable<UnitInfo> Units { get; set; }
}

/// <summary>
/// Information about a specific unit
/// </summary>
public class UnitInfo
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
}
