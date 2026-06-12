namespace UnitConversion.API.Models;

/// <summary>
/// Request model for unit conversion
/// </summary>
public class ConversionRequest
{
    /// <summary>
    /// Gets or sets the value to be converted
    /// </summary>
    public required decimal Value { get; set; }

    /// <summary>
    /// Gets or sets the source unit code (e.g., "m", "km", "ft")
    /// </summary>
    public required string FromUnit { get; set; }

    /// <summary>
    /// Gets or sets the target unit code (e.g., "m", "km", "ft")
    /// </summary>
    public required string ToUnit { get; set; }
}
