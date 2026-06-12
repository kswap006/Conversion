namespace UnitConversion.API.Models;

/// <summary>
/// Response model for unit conversion
/// </summary>
public class ConversionResponse
{
    /// <summary>
    /// Gets or sets the original value that was converted
    /// </summary>
    public required decimal Value { get; set; }

    /// <summary>
    /// Gets or sets the source unit code
    /// </summary>
    public required string FromUnit { get; set; }

    /// <summary>
    /// Gets or sets the target unit code
    /// </summary>
    public required string ToUnit { get; set; }

    /// <summary>
    /// Gets or sets the converted result value
    /// </summary>
    public required decimal Result { get; set; }

    /// <summary>
    /// Gets or sets the category of the units being converted
    /// </summary>
    public required string Category { get; set; }
}
