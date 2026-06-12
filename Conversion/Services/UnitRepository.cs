using UnitConversion.API.Models;

namespace UnitConversion.API.Services;

/// <summary>
/// Implementation of unit repository with hardcoded conversion factors
/// </summary>
public class UnitRepository : IUnitRepository
{
    private readonly List<Unit> _units;

    /// <summary>
    /// Initializes a new instance of the UnitRepository class with all supported units
    /// </summary>
    public UnitRepository()
    {
        _units = InitializeUnits();
    }

    /// <summary>
    /// Retrieves a unit by its code
    /// </summary>
    /// <param name="unitCode">The unit code to search for (case-insensitive)</param>
    /// <returns>The unit if found; otherwise null</returns>
    public Unit? GetUnit(string unitCode)
    {
        return _units.FirstOrDefault(u => u.Code.Equals(unitCode, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets all units in a specific category
    /// </summary>
    /// <param name="category">The conversion category</param>
    /// <returns>A collection of units in the specified category</returns>
    public IEnumerable<Unit> GetUnitsByCategory(ConversionCategory category)
    {
        return _units.Where(u => u.Category == category);
    }

    /// <summary>
    /// Gets all available conversion categories, ordered alphabetically
    /// </summary>
    /// <returns>An ordered collection of available categories</returns>
    public IEnumerable<ConversionCategory> GetAvailableCategories()
    {
        return _units.Select(u => u.Category).Distinct().OrderBy(c => c);
    }

    /// <summary>
    /// Initializes the list of all supported units with their conversion factors
    /// </summary>
    /// <returns>A list of all supported units</returns>
    private static List<Unit> InitializeUnits()
    {
        return new List<Unit>
        {
            // Length - base unit: meters
            new() { Code = "m", Name = "Meter", Symbol = "m", Category = ConversionCategory.Length, ConversionFactor = 1m },
            new() { Code = "km", Name = "Kilometer", Symbol = "km", Category = ConversionCategory.Length, ConversionFactor = 1000m },
            new() { Code = "cm", Name = "Centimeter", Symbol = "cm", Category = ConversionCategory.Length, ConversionFactor = 0.01m },
            new() { Code = "mm", Name = "Millimeter", Symbol = "mm", Category = ConversionCategory.Length, ConversionFactor = 0.001m },
            new() { Code = "ft", Name = "Foot", Symbol = "ft", Category = ConversionCategory.Length, ConversionFactor = 0.3048m },
            new() { Code = "in", Name = "Inch", Symbol = "in", Category = ConversionCategory.Length, ConversionFactor = 0.0254m },
            new() { Code = "mi", Name = "Mile", Symbol = "mi", Category = ConversionCategory.Length, ConversionFactor = 1609.344m },
            new() { Code = "yd", Name = "Yard", Symbol = "yd", Category = ConversionCategory.Length, ConversionFactor = 0.9144m },
            new() { Code = "nm", Name = "Nautical Mile", Symbol = "nm", Category = ConversionCategory.Length, ConversionFactor = 1852m },

            // Temperature - base unit: Celsius (handled specially in conversion service)
            new() { Code = "C", Name = "Celsius", Symbol = "°C", Category = ConversionCategory.Temperature, ConversionFactor = 1m },
            new() { Code = "F", Name = "Fahrenheit", Symbol = "°F", Category = ConversionCategory.Temperature, ConversionFactor = 1m },
            new() { Code = "K", Name = "Kelvin", Symbol = "K", Category = ConversionCategory.Temperature, ConversionFactor = 1m },

            // Weight/Mass - base unit: kilograms
            new() { Code = "kg", Name = "Kilogram", Symbol = "kg", Category = ConversionCategory.Weight, ConversionFactor = 1m },
            new() { Code = "g", Name = "Gram", Symbol = "g", Category = ConversionCategory.Weight, ConversionFactor = 0.001m },
            new() { Code = "mg", Name = "Milligram", Symbol = "mg", Category = ConversionCategory.Weight, ConversionFactor = 0.000001m },
            new() { Code = "lb", Name = "Pound", Symbol = "lb", Category = ConversionCategory.Weight, ConversionFactor = 0.453592m },
            new() { Code = "oz", Name = "Ounce", Symbol = "oz", Category = ConversionCategory.Weight, ConversionFactor = 0.0283495m },
            new() { Code = "t", Name = "Metric Tonne", Symbol = "t", Category = ConversionCategory.Weight, ConversionFactor = 1000m },

            // Volume - base unit: liters
            new() { Code = "L", Name = "Liter", Symbol = "L", Category = ConversionCategory.Volume, ConversionFactor = 1m },
            new() { Code = "mL", Name = "Milliliter", Symbol = "mL", Category = ConversionCategory.Volume, ConversionFactor = 0.001m },
            new() { Code = "gal_us", Name = "US Gallon", Symbol = "gal (US)", Category = ConversionCategory.Volume, ConversionFactor = 3.78541m },
            new() { Code = "gal_uk", Name = "UK Gallon", Symbol = "gal (UK)", Category = ConversionCategory.Volume, ConversionFactor = 4.54609m },
            new() { Code = "pint_us", Name = "US Pint", Symbol = "pt (US)", Category = ConversionCategory.Volume, ConversionFactor = 0.473176m },
            new() { Code = "fl_oz_us", Name = "US Fluid Ounce", Symbol = "fl oz (US)", Category = ConversionCategory.Volume, ConversionFactor = 0.0295735m },

            // Area - base unit: square meters
            new() { Code = "m2", Name = "Square Meter", Symbol = "m²", Category = ConversionCategory.Area, ConversionFactor = 1m },
            new() { Code = "km2", Name = "Square Kilometer", Symbol = "km²", Category = ConversionCategory.Area, ConversionFactor = 1000000m },
            new() { Code = "cm2", Name = "Square Centimeter", Symbol = "cm²", Category = ConversionCategory.Area, ConversionFactor = 0.0001m },
            new() { Code = "ha", Name = "Hectare", Symbol = "ha", Category = ConversionCategory.Area, ConversionFactor = 10000m },
            new() { Code = "ft2", Name = "Square Foot", Symbol = "ft²", Category = ConversionCategory.Area, ConversionFactor = 0.092903m },
            new() { Code = "acre", Name = "Acre", Symbol = "acre", Category = ConversionCategory.Area, ConversionFactor = 4046.86m },

            // Speed - base unit: meters per second
            new() { Code = "m/s", Name = "Meter per Second", Symbol = "m/s", Category = ConversionCategory.Speed, ConversionFactor = 1m },
            new() { Code = "km/h", Name = "Kilometer per Hour", Symbol = "km/h", Category = ConversionCategory.Speed, ConversionFactor = 0.277778m },
            new() { Code = "mph", Name = "Mile per Hour", Symbol = "mph", Category = ConversionCategory.Speed, ConversionFactor = 0.44704m },
            new() { Code = "knot", Name = "Knot", Symbol = "knot", Category = ConversionCategory.Speed, ConversionFactor = 0.51444m },
        };
    }
}
