namespace UnitConversion.API.Services;

/// <summary>
/// Exception thrown when a conversion operation fails
/// </summary>
public class ConversionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the ConversionException class with a specified error message
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception</param>
    public ConversionException(string message) : base(message) { }
}
