namespace UnitConversion.API.Models;

/// <summary>
/// Represents categories of unit conversions
/// </summary>
public enum ConversionCategory
{
    /// <summary>
    /// Units of length measurement (meters, feet, miles, etc.)
    /// </summary>
    Length,

    /// <summary>
    /// Units of temperature measurement (Celsius, Fahrenheit, Kelvin)
    /// </summary>
    Temperature,

    /// <summary>
    /// Units of weight/mass measurement (kilograms, pounds, ounces, etc.)
    /// </summary>
    Weight,

    /// <summary>
    /// Units of volume measurement (liters, gallons, pints, etc.)
    /// </summary>
    Volume,

    /// <summary>
    /// Units of area measurement (square meters, square feet, acres, etc.)
    /// </summary>
    Area,

    /// <summary>
    /// Units of speed/velocity measurement (m/s, km/h, mph, knots, etc.)
    /// </summary>
    Speed
}
